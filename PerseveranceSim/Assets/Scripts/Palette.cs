using UnityEngine;

/// <summary>
/// Paleta única del proyecto (art bible). Todo color del simulador debe salir de aquí.
/// Estilo: terreno marciano realista-estilizado, regolito ocre polvoriento, cielo caramelo,
/// sol duro y bajo con sombras largas.
/// </summary>
public static class Palette
{
    public static readonly Color Regolito        = Hex("#B5653A"); // suelo
    public static readonly Color Roca            = Hex("#6E3A26"); // rocas / basalto oxidado
    public static readonly Color Cielo           = Hex("#D9A877"); // cielo caramelo
    public static readonly Color RoverPrimario   = Hex("#E6E2DA"); // cuerpo blanco cerámico
    public static readonly Color RoverSecundario = Hex("#4A4D52"); // ruedas, mástil, metal
    public static readonly Color Sombra          = Hex("#3A2A30"); // sombra violeta oscura
    public static readonly Color Acento          = Hex("#38B6E0"); // sensores / UI
    public static readonly Color Alerta          = Hex("#D9482B"); // avisos de riesgo
    public static readonly Color TextoHUD        = Hex("#F2ECE4"); // texto claro del HUD

    public static readonly Color LuzSol          = Hex("#FFE6CC");
    public static readonly Color Niebla          = Hex("#C9956A");

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out var c);
        return c;
    }
}
