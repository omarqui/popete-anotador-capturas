// ----------------------------------------------------------------------------
//  Idioma de la interfaz: qué idioma toca según el ajuste y el de Windows.
// ----------------------------------------------------------------------------
static class Idiomas
{
    /// <summary>"es" o "en". Con Sistema: español si la interfaz de Windows es es-*, inglés en cualquier otro caso.</summary>
    public static string Resolver(ModoIdioma modo, string culturaWindows) => modo switch
    {
        ModoIdioma.Espanol => "es",
        ModoIdioma.Ingles => "en",
        _ => culturaWindows != null && (culturaWindows.Equals("es", StringComparison.OrdinalIgnoreCase)
                 || culturaWindows.StartsWith("es-", StringComparison.OrdinalIgnoreCase)) ? "es" : "en",
    };

    /// <summary>
    /// El modo con el que arranca: lo guardado si hay; si no, quien ya usaba Popete (había ajustes.json)
    /// sigue en español y una instalación nueva sigue a Windows.
    /// </summary>
    public static ModoIdioma Inicial(bool habiaArchivo, ModoIdioma? guardado)
        => guardado ?? (habiaArchivo ? ModoIdioma.Espanol : ModoIdioma.Sistema);

    /// <summary>Cultura de la interfaz de Windows («es-ES»); "" si no se pudo saber.</summary>
    public static string CulturaWindows()
    {
        try { return new System.Globalization.CultureInfo(GetUserDefaultUILanguage()).Name; }
        catch { return ""; }
    }

    [DllImport("kernel32.dll")]
    static extern ushort GetUserDefaultUILanguage();
}
