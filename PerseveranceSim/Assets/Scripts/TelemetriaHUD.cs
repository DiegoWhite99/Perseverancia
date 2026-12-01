using TMPro;
using UnityEngine;

/// <summary>
/// Panel de telemetría del rover: lee <see cref="RoverController"/> y actualiza los textos del HUD.
/// También mide la pendiente del terreno bajo el rover y guarda los máximos de la sesión.
/// </summary>
public class TelemetriaHUD : MonoBehaviour
{
    [SerializeField] RoverController rover;
    [SerializeField] TextMeshProUGUI textoDatos;
    [SerializeField] TextMeshProUGUI textoAlerta;
    [SerializeField] UnityEngine.UI.Image fondoAlerta;
    [Tooltip("Veces por segundo que se refresca el texto.")]
    [SerializeField] float refrescosPorSegundo = 10f;

    float alturaInicial, tiempoInicio, siguienteRefresco;
    float inclinacionMaxima, pendienteMaxima, velocidadMaxima;
    readonly RaycastHit[] impactos = new RaycastHit[8];

    void Start()
    {
        if (rover == null) rover = FindAnyObjectByType<RoverController>();
        if (rover != null) alturaInicial = rover.transform.position.y;
        tiempoInicio = Time.time;
        if (textoAlerta != null) textoAlerta.text = "";
        if (fondoAlerta != null) fondoAlerta.enabled = false;
    }

    void Update()
    {
        if (rover == null || textoDatos == null) return;

        float pendiente = PendienteTerreno();
        inclinacionMaxima = Mathf.Max(inclinacionMaxima, rover.Inclinacion);
        pendienteMaxima = Mathf.Max(pendienteMaxima, pendiente);
        velocidadMaxima = Mathf.Max(velocidadMaxima, Mathf.Abs(rover.VelocidadAvance));

        if (Time.unscaledTime < siguienteRefresco) return;
        siguienteRefresco = Time.unscaledTime + 1f / Mathf.Max(1f, refrescosPorSegundo);

        string acento = "#" + ColorUtility.ToHtmlStringRGB(Palette.Acento);
        float v = rover.VelocidadAvance;
        float t = Time.time - tiempoInicio;

        textoDatos.text =
            $"<color={acento}><b>TELEMETRÍA · PERSEVERANCE</b></color>\n<mspace=0.56em>" +
            $"Velocidad     {v,6:0.00} m/s  ({v * 3.6f,5:0.0} km/h)\n" +
            $"Modo          {(rover.ModoVelocidadReal ? "REAL (4.2 cm/s)" : "SIMULADOR")}{(rover.Frenando ? "  · FRENO" : "")}\n" +
            $"Cabeceo       {rover.Cabeceo,6:0.0}°\n" +
            $"Alabeo        {rover.Alabeo,6:0.0}°\n" +
            $"Inclinación   {rover.Inclinacion,6:0.0}°\n" +
            $"Pendiente     {pendiente,6:0.0}°  (suelo)\n" +
            $"Rumbo         {rover.Rumbo,6:0}°  {PuntoCardinal(rover.Rumbo)}\n" +
            $"Altitud       {rover.transform.position.y - alturaInicial,6:+0.0;-0.0;0.0} m\n" +
            $"Distancia     {rover.DistanciaRecorrida,6:0.0} m\n" +
            $"Ruedas suelo  {rover.RuedasEnContacto} / {rover.TotalRuedas}\n" +
            $"Tiempo        {Mathf.FloorToInt(t / 60f):00}:{t % 60f:00.0}\n" +
            $"<color={acento}>Máx.</color> incl {inclinacionMaxima:0.0}° · pend {pendienteMaxima:0.0}° · vel {velocidadMaxima:0.00} m/s\n" +
            $"</mspace><size=80%><alpha=#AA>W/S avanzar · A/D girar · Espacio freno · Shift modo</size>";

        ActualizarAlerta();
    }

    void ActualizarAlerta()
    {
        if (textoAlerta == null) return;
        string mensaje = "";
        float inc = rover.Inclinacion;
        if (inc >= rover.inclinacionCritica) mensaje = $"¡RIESGO DE VUELCO! Inclinación {inc:0}°";
        else if (inc >= rover.inclinacionSegura) mensaje = $"PRECAUCIÓN: inclinación {inc:0}° (> {rover.inclinacionSegura:0}°)";
        else if (rover.RuedasEnContacto < rover.TotalRuedas) mensaje = $"Ruedas sin contacto: {rover.TotalRuedas - rover.RuedasEnContacto}";

        textoAlerta.text = mensaje;
        if (fondoAlerta != null) fondoAlerta.enabled = mensaje.Length > 0;
    }

    float PendienteTerreno()
    {
        // Se ignoran los colliders del propio rover; se toma el impacto más cercano con el suelo.
        var origen = rover.transform.position + Vector3.up * 2f;
        int n = Physics.RaycastNonAlloc(origen, Vector3.down, impactos, 10f, ~0, QueryTriggerInteraction.Ignore);
        float mejor = float.MaxValue, pendiente = 0f;
        for (int i = 0; i < n; i++)
        {
            var h = impactos[i];
            if (h.collider.transform.IsChildOf(rover.transform)) continue;
            if (h.distance < mejor) { mejor = h.distance; pendiente = Vector3.Angle(h.normal, Vector3.up); }
        }
        return pendiente;
    }

    static string PuntoCardinal(float grados)
    {
        string[] p = { "N", "NE", "E", "SE", "S", "SO", "O", "NO" };
        return p[Mathf.RoundToInt(Mathf.Repeat(grados, 360f) / 45f) % 8];
    }
}
