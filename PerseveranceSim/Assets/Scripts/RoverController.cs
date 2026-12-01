using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Conducción del rover: 6 ruedas con tracción (WheelCollider), dirección en las 4 ruedas de las
/// esquinas (las delanteras y traseras giran en sentidos opuestos, como en el Perseverance real).
/// Controles: W/S o flechas arriba/abajo = avanzar/retroceder · A/D o flechas = girar ·
/// Espacio = freno · Shift = modo velocidad real.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class RoverController : MonoBehaviour
{
    [System.Serializable]
    public class Rueda
    {
        public WheelCollider collider;
        public Transform visual;
        public bool direccional;
        public bool delantera;
    }

    public Rueda[] ruedas;

    [Header("Conducción")]
    [Tooltip("Torque del motor por rueda (N·m).")]
    public float torqueMotor = 200f;
    [Tooltip("Velocidad máxima en modo simulador (m/s).")]
    public float velocidadMaxima = 1.5f;
    [Tooltip("Velocidad máxima real del Perseverance (m/s). ~4.2 cm/s.")]
    public float velocidadMaximaReal = 0.042f;
    [Tooltip("Ángulo máximo de giro de las ruedas de las esquinas (grados).")]
    public float anguloGiroMax = 30f;
    public float torqueFreno = 1200f;

    [Header("Física")]
    [Tooltip("Centro de masa local; bajo para mayor estabilidad.")]
    public Vector3 centroDeMasa = new Vector3(0f, 0.55f, 0f);
    [Tooltip("Agarre de las ruedas (coeficiente de fricción efectivo). Pendiente máxima teórica ≈ atan(traccion): 0.65 ≈ 33°. 1 = suelo firme.")]
    [Range(0.2f, 2f)] public float traccion = 0.65f;

    [Header("Límites de seguridad (referencia NASA)")]
    [Tooltip("Inclinación máxima recomendada para conducir (grados). El Perseverance evita pendientes > 30°.")]
    public float inclinacionSegura = 30f;
    [Tooltip("Inclinación a la que el rover corre riesgo de volcar (grados). Diseñado para soportar 45°.")]
    public float inclinacionCritica = 45f;

    Rigidbody rb;
    float acelerador, giro;
    bool freno, modoReal;
    Vector3 ultimaPosicion;

    /// <summary>Velocidad de avance actual en m/s (negativa en reversa).</summary>
    public float VelocidadAvance => rb ? Vector3.Dot(rb.linearVelocity, transform.forward) : 0f;
    /// <summary>Inclinación total del chasis respecto a la horizontal, en grados.</summary>
    public float Inclinacion => Vector3.Angle(transform.up, Vector3.up);
    /// <summary>Cabeceo en grados: positivo = morro arriba (subiendo).</summary>
    public float Cabeceo => Mathf.Asin(Mathf.Clamp(transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
    /// <summary>Alabeo en grados: positivo = inclinado hacia la derecha.</summary>
    public float Alabeo => -Mathf.Asin(Mathf.Clamp(transform.right.y, -1f, 1f)) * Mathf.Rad2Deg;
    /// <summary>Rumbo en grados (0 = norte/+Z, 90 = este/+X).</summary>
    public float Rumbo => transform.eulerAngles.y;
    /// <summary>Distancia horizontal recorrida en metros desde el inicio.</summary>
    public float DistanciaRecorrida { get; private set; }
    public int TotalRuedas => ruedas != null ? ruedas.Length : 0;
    public bool ModoVelocidadReal => modoReal;
    public bool Frenando => freno;

    /// <summary>Número de ruedas tocando el suelo.</summary>
    public int RuedasEnContacto
    {
        get
        {
            int n = 0;
            if (ruedas != null)
                foreach (var r in ruedas)
                    if (r.collider != null && r.collider.isGrounded) n++;
            return n;
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = centroDeMasa;
        ultimaPosicion = transform.position;
        foreach (var r in ruedas)
        {
            if (r.collider == null) continue;
            var f = r.collider.forwardFriction; f.stiffness = traccion; r.collider.forwardFriction = f;
            var s = r.collider.sidewaysFriction; s.stiffness = traccion; r.collider.sidewaysFriction = s;
        }
    }

    void Update()
    {
        LeerEntrada();
        foreach (var r in ruedas)
        {
            if (r.collider == null || r.visual == null) continue;
            r.collider.GetWorldPose(out var pos, out var rot);
            r.visual.SetPositionAndRotation(pos, rot);
        }
    }

    void LeerEntrada()
    {
        var k = Keyboard.current;
        acelerador = giro = 0f;
        freno = false;
        if (k == null) return;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) acelerador += 1f;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) acelerador -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) giro += 1f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) giro -= 1f;
        freno = k.spaceKey.isPressed;
        if (k.leftShiftKey.wasPressedThisFrame) modoReal = !modoReal;
    }

    void FixedUpdate()
    {
        var p = transform.position;
        DistanciaRecorrida += new Vector2(p.x - ultimaPosicion.x, p.z - ultimaPosicion.z).magnitude;
        ultimaPosicion = p;

        float limite = modoReal ? velocidadMaximaReal : velocidadMaxima;
        bool sinPotencia = acelerador == 0f || freno;

        // Control de velocidad suave (proporcional) sobre la velocidad del chasis. Con la gravedad
        // baja de Marte la tracción es poca: si una rueda patina (gira mucho más rápido que el
        // límite) se le corta el torque, pero sin frenarla, para no bloquearla.
        float vDeseada = acelerador * limite;
        float factor = Mathf.Clamp((vDeseada - VelocidadAvance) / Mathf.Max(limite * 0.25f, 0.01f), -1f, 1f);

        foreach (var r in ruedas)
        {
            if (r.collider == null) continue;

            if (sinPotencia)
            {
                r.collider.motorTorque = 0f;
                r.collider.brakeTorque = torqueFreno;
            }
            else
            {
                float vRueda = r.collider.rpm * 2f * Mathf.PI / 60f * r.collider.radius;
                bool patina = Mathf.Abs(vRueda) > limite * 1.5f && Mathf.Sign(vRueda) == Mathf.Sign(factor);
                r.collider.motorTorque = patina ? 0f : factor * torqueMotor;
                r.collider.brakeTorque = 0f;
            }

            if (r.direccional)
                r.collider.steerAngle = giro * anguloGiroMax * (r.delantera ? 1f : -1f);
        }
    }
}
