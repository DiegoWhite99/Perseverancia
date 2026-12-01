using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Genera un terreno marciano procedural: colinas suaves, campos de dunas, cráteres con borde
/// elevado y una zona plana de aterrizaje en el centro. Las pendientes fuertes se pintan con
/// textura de roca y se reparten rocas sobre la superficie.
/// Uso (en el Editor): clic derecho en el componente > "Generar terreno".
/// </summary>
public class GeneradorTerreno : MonoBehaviour
{
    [Header("General")]
    public int semilla = 42;
    [Tooltip("Lado del terreno en metros.")]
    public float tamano = 400f;
    [Tooltip("Altura máxima representable en metros.")]
    public float alturaMax = 60f;
    [Tooltip("Resolución del heightmap (2^n + 1).")]
    public int resolucion = 513;

    [Header("Relieve")]
    [Tooltip("Altura base (m) para que los cráteres puedan excavar.")]
    public float alturaBase = 25f;
    public float alturaColinas = 10f;
    public float alturaDunas = 1.6f;
    [Tooltip("Longitud de onda de las dunas en metros.")]
    public float longitudDunas = 14f;
    [Tooltip("Radio (m) de la zona plana de aterrizaje en el centro.")]
    public float radioZonaPlana = 30f;

    [Header("Cráteres")]
    public int numCrateres = 14;
    public Vector2 radioCrater = new Vector2(6f, 40f);
    [Tooltip("Profundidad relativa al radio (cráteres simples ~0.2 del diámetro).")]
    public float profundidadRelativa = 0.35f;
    [Tooltip("Altura del borde relativa al radio.")]
    public float bordeRelativo = 0.08f;

    [Header("Superficie")]
    [Tooltip("Pendiente (grados) a partir de la cual se pinta roca.")]
    public float pendienteRoca = 22f;
    public int numRocas = 220;
    public Vector2 tamanoRocas = new Vector2(0.25f, 2.0f);
    public Material materialRoca;

    struct Crater { public Vector2 centro; public float radio; }

#if UNITY_EDITOR
    const string Carpeta = "Assets/Terrain";

    [ContextMenu("Generar terreno")]
    public void Generar()
    {
        if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets", "Terrain");
        var rnd = new System.Random(semilla);
        float ox = (float)rnd.NextDouble() * 1000f, oz = (float)rnd.NextDouble() * 1000f;

        // --- Cráteres (fuera de la zona plana) ---
        var crateres = new List<Crater>();
        for (int intentos = 0; crateres.Count < numCrateres && intentos < 500; intentos++)
        {
            float r = Mathf.Lerp(radioCrater.x, radioCrater.y, Mathf.Pow((float)rnd.NextDouble(), 1.8f));
            var c = new Vector2(((float)rnd.NextDouble() - 0.5f) * (tamano - 2 * r), ((float)rnd.NextDouble() - 0.5f) * (tamano - 2 * r));
            if (c.magnitude < radioZonaPlana + r * 1.4f) continue;
            crateres.Add(new Crater { centro = c, radio = r });
        }

        // --- Alturas ---
        float alturaCentro = alturaBase;
        var alturas = new float[resolucion, resolucion];
        float dirDunas = (float)rnd.NextDouble() * Mathf.PI;
        var ejeDunas = new Vector2(Mathf.Cos(dirDunas), Mathf.Sin(dirDunas));
        for (int iz = 0; iz < resolucion; iz++)
        for (int ix = 0; ix < resolucion; ix++)
        {
            float x = (ix / (float)(resolucion - 1) - 0.5f) * tamano;
            float z = (iz / (float)(resolucion - 1) - 0.5f) * tamano;
            var pos = new Vector2(x, z);

            float h = alturaBase;
            h += (Fbm(x * 0.006f + ox, z * 0.006f + oz, 4) - 0.5f) * 2f * alturaColinas;

            // Dunas: crestas transversales al viento, moduladas por ruido para que no sean regulares.
            float zonaDunas = Mathf.SmoothStep(0f, 1f, (Fbm(x * 0.008f + oz, z * 0.008f + ox, 2) - 0.45f) * 4f);
            float fase = Vector2.Dot(pos, ejeDunas) / longitudDunas * 2f * Mathf.PI + Fbm(x * 0.03f, z * 0.03f, 2) * 6f;
            float cresta = 1f - Mathf.Abs(Mathf.Sin(fase * 0.5f));
            h += cresta * cresta * alturaDunas * zonaDunas;

            // Rugosidad fina.
            h += (Fbm(x * 0.15f + ox, z * 0.15f + oz, 2) - 0.5f) * 0.25f;

            // Zona plana de aterrizaje.
            float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(radioZonaPlana * 0.6f, radioZonaPlana * 1.6f, pos.magnitude));
            h = Mathf.Lerp(alturaCentro, h, t);

            // Cráteres: cuenco parabólico + borde elevado que decae hacia afuera.
            foreach (var c in crateres)
            {
                float d = Vector2.Distance(pos, c.centro) / c.radio;
                if (d > 2.5f) continue;
                float prof = profundidadRelativa * c.radio;
                float borde = bordeRelativo * c.radio;
                if (d < 1f) h += prof * (d * d - 1f) + borde * d * d * d;
                else h += borde * Mathf.Exp(-(d - 1f) * (d - 1f) / 0.18f);
            }

            alturas[iz, ix] = Mathf.Clamp01(h / alturaMax);
        }

        // --- TerrainData ---
        string rutaDatos = Carpeta + "/MarteTerrainData.asset";
        var datos = AssetDatabase.LoadAssetAtPath<TerrainData>(rutaDatos);
        if (datos == null) { datos = new TerrainData(); AssetDatabase.CreateAsset(datos, rutaDatos); }
        datos.heightmapResolution = resolucion;
        datos.size = new Vector3(tamano, alturaMax, tamano);
        datos.SetHeights(0, 0, alturas);

        // --- Capas de textura ---
        var capaRegolito = CrearCapa("Regolito", Palette.Regolito, 0.10f, 8f, 11);
        var capaRoca = CrearCapa("RocaTerreno", Palette.Roca, 0.22f, 4f, 23);
        datos.terrainLayers = new[] { capaRegolito, capaRoca };

        int resAlpha = 512;
        datos.alphamapResolution = resAlpha;
        var alpha = new float[resAlpha, resAlpha, 2];
        for (int y = 0; y < resAlpha; y++)
        for (int x = 0; x < resAlpha; x++)
        {
            float pend = datos.GetSteepness(x / (float)(resAlpha - 1), y / (float)(resAlpha - 1));
            float wr = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pendienteRoca - 6f, pendienteRoca + 6f, pend));
            alpha[y, x, 0] = 1f - wr;
            alpha[y, x, 1] = wr;
        }
        datos.SetAlphamaps(0, 0, alpha);
        EditorUtility.SetDirty(datos);

        // --- GameObject del terreno ---
        var terreno = GetComponentInChildren<Terrain>();
        if (terreno == null)
        {
            var go = Terrain.CreateTerrainGameObject(datos);
            go.name = "TerrenoMarte";
            go.transform.SetParent(transform, false);
            terreno = go.GetComponent<Terrain>();
        }
        terreno.terrainData = datos;
        terreno.GetComponent<TerrainCollider>().terrainData = datos;
        terreno.materialTemplate = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.defaultTerrainMaterial;
        terreno.heightmapPixelError = 3f;
        terreno.basemapDistance = 250f;
        // El centro de la zona plana queda en y = 0.
        terreno.transform.localPosition = new Vector3(-tamano / 2f, -alturaCentro, -tamano / 2f);

        GenerarRocas(terreno, rnd);
        AssetDatabase.SaveAssets();
        Debug.Log($"[GeneradorTerreno] Terreno generado: {tamano} m, {crateres.Count} cráteres, {numRocas} rocas.");
    }

    void GenerarRocas(Terrain terreno, System.Random rnd)
    {
        var contenedor = transform.Find("Rocas");
        if (contenedor != null) DestroyImmediate(contenedor.gameObject);
        contenedor = new GameObject("Rocas").transform;
        contenedor.SetParent(transform, false);

        for (int i = 0; i < numRocas; i++)
        {
            var p = new Vector3(((float)rnd.NextDouble() - 0.5f) * (tamano - 10f), 0f, ((float)rnd.NextDouble() - 0.5f) * (tamano - 10f));
            if (new Vector2(p.x, p.z).magnitude < 12f) continue; // deja libre el punto de inicio
            float s = Mathf.Lerp(tamanoRocas.x, tamanoRocas.y, Mathf.Pow((float)rnd.NextDouble(), 2.5f));
            var roca = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            roca.name = "Roca_" + i;
            roca.transform.SetParent(contenedor, false);
            roca.transform.localScale = new Vector3(s * Rango(rnd, 0.8f, 1.4f), s * Rango(rnd, 0.4f, 0.8f), s * Rango(rnd, 0.8f, 1.4f));
            p.y = terreno.SampleHeight(p) + terreno.transform.position.y + roca.transform.localScale.y * 0.2f;
            roca.transform.position = p;
            roca.transform.rotation = Quaternion.Euler(Rango(rnd, -15f, 15f), Rango(rnd, 0f, 360f), Rango(rnd, -15f, 15f));
            if (materialRoca != null) roca.GetComponent<Renderer>().sharedMaterial = materialRoca;
        }
    }

    TerrainLayer CrearCapa(string nombre, Color color, float variacion, float tile, int semillaTextura)
    {
        string rutaTex = $"{Carpeta}/{nombre}.png";
        const int res = 256;
        var tex = new Texture2D(res, res, TextureFormat.RGB24, false);
        var rng = new System.Random(semillaTextura);
        float o = (float)rng.NextDouble() * 100f;
        for (int y = 0; y < res; y++)
        for (int x = 0; x < res; x++)
        {
            // Ruido periódico (tileable) muestreando un toro en 4D aproximado con dos Perlin.
            float u = x / (float)res * Mathf.PI * 2f, v = y / (float)res * Mathf.PI * 2f;
            float n = Mathf.PerlinNoise(Mathf.Cos(u) * 2f + o, Mathf.Sin(u) * 2f + Mathf.Cos(v) * 2f) * 0.6f
                    + Mathf.PerlinNoise(Mathf.Sin(v) * 6f + o, Mathf.Cos(u) * 6f + Mathf.Sin(v) * 6f) * 0.4f;
            float grano = (float)rng.NextDouble() * 0.35f;
            float k = 1f + (n - 0.5f) * 2f * variacion + (grano - 0.17f) * variacion;
            tex.SetPixel(x, y, color * k);
        }
        tex.Apply();
        System.IO.File.WriteAllBytes(rutaTex, tex.EncodeToPNG());
        DestroyImmediate(tex);
        AssetDatabase.ImportAsset(rutaTex);
        var texAsset = AssetDatabase.LoadAssetAtPath<Texture2D>(rutaTex);

        string rutaCapa = $"{Carpeta}/{nombre}.terrainlayer";
        var capa = AssetDatabase.LoadAssetAtPath<TerrainLayer>(rutaCapa);
        if (capa == null) { capa = new TerrainLayer(); AssetDatabase.CreateAsset(capa, rutaCapa); }
        capa.diffuseTexture = texAsset;
        capa.tileSize = new Vector2(tile, tile);
        capa.smoothness = 0.05f;
        EditorUtility.SetDirty(capa);
        return capa;
    }
#endif

    static float Rango(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);

    static float Fbm(float x, float y, int octavas)
    {
        float suma = 0f, amp = 0.5f, total = 0f;
        for (int i = 0; i < octavas; i++)
        {
            suma += Mathf.PerlinNoise(x, y) * amp;
            total += amp;
            x *= 2.03f; y *= 2.03f; amp *= 0.5f;
        }
        return suma / total;
    }
}
