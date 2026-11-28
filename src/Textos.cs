// ----------------------------------------------------------------------------
//  Textos de la interfaz: ITextos (la tabla), T (el idioma actual).
//  Un texto fijo es una propiedad; uno con valores o plural, un método.
//  En el lugar de uso siempre T.Actual.X: nunca en const, static readonly ni campos
//  que se llenen una vez, para que el idioma cambie en caliente.
// ----------------------------------------------------------------------------
interface ITextos
{
    /// <summary>"es" o "en".</summary>
    string Lang { get; }

    // ---- Común
    string ComunCancelar { get; }
    string ComunCerrar { get; }
    string ComunAbrir { get; }
    string ComunSi { get; }
    string ComunNo { get; }

    // ---- Bandeja
    string BandejaRetomar { get; }
    string BandejaHistorial { get; }
    string BandejaAbrirPortapapeles { get; }
    string BandejaPausar { get; }
    string BandejaReanudar { get; }
    string BandejaIniciarConWindows { get; }
    string BandejaAjustes { get; }
    string BandejaSugerencia { get; }
    string BandejaSalir { get; }
    string BandejaEnPausa { get; }
    string BandejaActualizar { get; }

    // ---- Ajustes
    string AjustesIdioma { get; }
    string AjustesIdiomaSistema { get; }
    string AjustesIdiomaEspanol { get; }
    string AjustesIdiomaIngles { get; }
    string AjustesIdiomaNota { get; }
    string AjustesReiniciar { get; }
}

static class T
{
    static ITextos _actual = new TextosEs();

    /// <summary>La tabla del idioma actual. Nunca null; empieza en español.</summary>
    public static ITextos Actual => _actual;

    /// <summary>"es" o "en".</summary>
    public static string Lang => _actual.Lang;

    /// <summary>Cultura del idioma actual (fechas, números).</summary>
    public static System.Globalization.CultureInfo Cultura { get; private set; } = new System.Globalization.CultureInfo("es");

    /// <summary>Se dispara cuando el idioma cambió de verdad.</summary>
    public static event Action Changed;

    /// <summary>
    /// Fija el idioma: "es" o "en" (sin distinguir mayúsculas). Cualquier otro valor lanza
    /// <see cref="ArgumentException"/>: Idiomas.Resolver solo devuelve esos dos.
    /// </summary>
    public static void Fijar(string lang)
    {
        ITextos nueva = lang?.ToLowerInvariant() switch
        {
            "es" => new TextosEs(),
            "en" => new TextosEn(),
            _ => throw new ArgumentException("Idioma no soportado: " + lang, nameof(lang)),
        };
        if (nueva.Lang == _actual.Lang) return;
        _actual = nueva;
        Cultura = new System.Globalization.CultureInfo(nueva.Lang);
        Changed?.Invoke();
    }
}
