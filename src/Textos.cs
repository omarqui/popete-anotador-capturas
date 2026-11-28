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
    string ComunSubtitulo { get; }
    string ComunTeclaEspacio { get; }
    string ComunTeclaRetroceso { get; }
    string ComunTeclaSupr { get; }
    string ComunTeclaInsert { get; }
    string ComunTeclaInicio { get; }
    string ComunTeclaFin { get; }
    string ComunTeclaRePag { get; }
    string ComunTeclaAvPag { get; }
    string ComunTeclaNum(int n);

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
    string AjustesTitulo(string app);
    string AjustesPaginaGeneral { get; }
    string AjustesGeneralDesc { get; }
    string AjustesModoTrabajo { get; }
    string AjustesModoPestanas { get; }
    string AjustesModoLugar { get; }
    string AjustesModoFallo { get; }
    string AjustesModoNota { get; }
    string AjustesTema { get; }
    string AjustesTemaClaro { get; }
    string AjustesTemaOscuro { get; }
    string AjustesInicioNota { get; }
    string AjustesInicioBloqueado { get; }
    string AjustesPaginaDibujo { get; }
    string AjustesDibujoDesc { get; }
    string AjustesGrosor { get; }
    string AjustesGrosorFino { get; }
    string AjustesGrosorMedio { get; }
    string AjustesGrosorGrueso { get; }
    string AjustesRotar { get; }
    string AjustesRotarNota { get; }
    string AjustesSeleccion { get; }
    string AjustesSegundos(int n);
    string AjustesSeleccionNota { get; }
    string AjustesPaginaIdeas { get; }
    string AjustesIdeasDesc { get; }
    string AjustesEncabezado { get; }
    string AjustesEncabezadoNota { get; }
    string AjustesNumerar { get; }
    string AjustesNumerarConIdea { get; }
    string AjustesTodos { get; }
    string AjustesNumerarNota { get; }
    string AjustesTamanoNumeros { get; }
    string AjustesTamanoNormal { get; }
    string AjustesTamanoGrande { get; }
    string AjustesTamanoMuyGrande { get; }
    string AjustesTamanoEnorme { get; }
    string AjustesPaginaCopiar { get; }
    string AjustesCopiarDesc { get; }
    string AjustesCerrarAlCopiar { get; }
    string AjustesCerrarAlCopiarNota { get; }
    string AjustesCarpetaGuardar { get; }
    string AjustesCambiar { get; }
    string AjustesCambiarTip { get; }
    string AjustesPaginaHistorial { get; }
    string AjustesHistorialDesc { get; }
    string AjustesAtajo { get; }
    string AjustesAtajoAyuda { get; }
    string AjustesAtajoCambiarTip { get; }
    string AjustesAtajoQuitar { get; }
    string AjustesAtajoQuitarTip { get; }
    string AjustesAtajoGrabando { get; }
    string AjustesAtajoNinguno { get; }
    string AjustesAtajoOcupado { get; }
    string AjustesAtajoGrabandoNota { get; }
    string AjustesAtajoInvalido { get; }
    string AjustesConservar { get; }
    string AjustesTodas { get; }
    string AjustesConservarNota { get; }
    string AjustesCarpetaHistorial { get; }
    string AjustesAbrirExplorador { get; }
    string AjustesPaginaActualizaciones { get; }
    string AjustesActualizacionesDesc { get; }
    string AjustesUltimaRevision(DateTime t);
    string AjustesVersionInstalada(string version);
    string AjustesActNoStore { get; }
    string AjustesActNoStoreDetalle(string instalada);
    string AjustesActBuscando { get; }
    string AjustesActAlDia { get; }
    string AjustesActHayNueva(string version);
    string AjustesActHayNuevaDetalle(string instalada);
    string AjustesActDescargando { get; }
    string AjustesActDescargandoDetalle { get; }
    string AjustesActFallo { get; }
    string AjustesActFalloDetalle { get; }
    string AjustesActNunca { get; }
    string AjustesActActualizarAhora { get; }
    string AjustesActActualizarAhoraTip { get; }
    string AjustesActBuscar { get; }
    string AjustesActBuscarTip { get; }
    string AjustesActAuto { get; }
    string AjustesActAutoNota { get; }
    string AjustesActStoreNota { get; }
    string AjustesActStoreTip { get; }
    string AjustesPaginaAcerca { get; }
    string AjustesSubtituloAcercaDe(string subtitulo);
    string AjustesVersion { get; }
    string AjustesAutor { get; }
    string AjustesContacto { get; }
    string AjustesInstalacion { get; }
    string AjustesSinInstalar { get; }
    string AjustesSistema { get; }
    string AjustesDatos { get; }
    string AjustesCopiarInfo { get; }
    string AjustesCopiarInfoTip { get; }
    string AjustesCopiada { get; }
    string AjustesNoSePudoCopiar { get; }
    string AjustesNovedades { get; }
    string AjustesNovedadesTip { get; }
    string AjustesSugerencia { get; }
    string AjustesSugerenciaTip { get; }
    string AjustesVersionDesarrollo(string commit);

    // ---- Diálogo
    string DialogoEntendido { get; }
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
