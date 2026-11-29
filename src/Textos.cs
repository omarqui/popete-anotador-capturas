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
    /// <summary>Estado de una opción elegida, para los lectores de pantalla.</summary>
    string ComunElegido { get; }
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
    string BandejaCargando { get; }
    string BandejaSinCapturas { get; }
    string BandejaVerHistorialCompleto { get; }
    string BandejaFilaCaptura(DateTime t, int ancho, int alto, bool abierta);
    string BandejaActivo { get; }
    string BandejaSnipFallo { get; }
    string BandejaAtajoOcupado(string atajo);
    string BandejaSinImagen { get; }
    string BandejaVersionNueva { get; }
    string BandejaVersionNuevaTexto { get; }
    string BandejaDescargando { get; }

    // ---- Ajustes
    string AjustesIdioma { get; }
    string AjustesIdiomaSistema { get; }
    string AjustesIdiomaEspanol { get; }
    string AjustesIdiomaIngles { get; }
    string AjustesIdiomaNota { get; }
    string AjustesReiniciar { get; }
    string AjustesTitulo(string app);

    // ---- Nueva captura
    string CuentaEscCancela { get; }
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
    string BandejaNuevaCaptura { get; }
    string BandejaConRetraso { get; }
    string BandejaAbrirApp(string app);
    string RetrasoSegundos(int n);
    string AjustesCapturasDeOtras { get; }
    string AjustesCapturasDeOtrasNota { get; }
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
    string PestanasNuevaPestanaTip { get; }
    string PestanaNuevaTitulo { get; }
    string NuevaArrastra { get; }
    string AjustesVersionInstalada(string version);
    string NuevaFiltroImagenes { get; }
    string PestanaNuevaVentana(string app);
    string NuevaTomarCaptura { get; }
    string NuevaAbrir { get; }
    string NuevaPegar { get; }
    string NuevaConRetraso { get; }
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
    string AjustesVerIntro { get; }
    string AjustesVerIntroTip { get; }
    string AjustesVersionDesarrollo(string commit);

    // ---- Rápido
    string RapidoTitulo(string app);
    string RapidoEncabezado { get; }
    string RapidoAyudaSiguiente { get; }
    string RapidoAyudaPegar { get; }
    string RapidoAyudaEditar { get; }
    string RapidoAyudaEliminar { get; }
    string RapidoAyudaCerrar { get; }
    string RapidoArrastrar { get; }
    string RapidoEliminarTip { get; }
    string RapidoAbrir { get; }
    string RapidoAbrirTip { get; }
    string RapidoAbiertaEnEditor { get; }
    string RapidoNoSePudoEliminar(string motivo);
    string RapidoEliminada { get; }
    string RapidoNoQuedan { get; }
    string RapidoNoSePudoCopiar { get; }
    string RapidoNoSePudoArrastrar { get; }
    string RapidoDetalleFila(int ancho, int alto, bool abierta);
    string RapidoDetalleVista(DateTime t, int ancho, int alto, bool abierta);
    string RapidoNombreArchivo(DateTime t);

    // ---- Historial
    string HistorialTitulo(string app);
    string HistorialActualizar { get; }
    string HistorialActualizarTip { get; }
    string HistorialAbrirCarpeta { get; }
    string HistorialAbrirCarpetaTip { get; }
    string HistorialContador(int n);
    string HistorialVacio { get; }
    string HistorialRetomar { get; }
    string HistorialRetomarTip { get; }
    string HistorialEliminar { get; }
    string HistorialEliminarTip { get; }
    string HistorialDobleClic { get; }
    string HistorialAbiertaTitulo { get; }
    string HistorialAbiertaTexto { get; }
    string HistorialEliminarTitulo { get; }
    string HistorialEliminarTexto { get; }
    string HistorialNoSePudoEliminar { get; }
    string HistorialFila(DateTime t, int ancho, int alto, bool abierta);

    // ---- Novedades
    string NovedadesTitulo(string app);
    string NovedadesGlobo(string version);
    string NovedadesGloboTexto { get; }

    // ---- Barra
    string BarraSeleccionar { get; }
    string BarraSeleccionarAyuda { get; }
    string BarraLapiz { get; }
    string BarraFlecha { get; }
    string BarraFlechaAyuda { get; }
    string BarraResaltador { get; }
    string BarraLinea { get; }
    string BarraLineaAyuda { get; }
    string BarraRectangulo { get; }
    string BarraRectanguloAyuda { get; }
    string BarraOvalo { get; }
    string BarraOvaloAyuda { get; }
    string BarraTexto { get; }
    string BarraBorrador { get; }
    string BarraBorradorAyuda { get; }
    string BarraRecortar { get; }
    string BarraRecortarAyuda { get; }
    string BarraPasarAOtras { get; }
    string BarraRestablecer { get; }
    string BarraRestablecerTip { get; }
    string BarraArrastrarTip { get; }
    string BarraColorRojo { get; }
    string BarraColorAmarillo { get; }
    string BarraColorVerde { get; }
    string BarraColorAzul { get; }
    string BarraColorMorado { get; }
    string BarraColorNaranja { get; }
    string BarraColorNegro { get; }
    string BarraColorBlanco { get; }
    string BarraGrosorTip(string nombre, double size);
    string BarraDeshacerTip { get; }
    string BarraRehacerTip { get; }
    string BarraQuitarAnotaciones { get; }
    string BarraRecientesTip { get; }
    string BarraRecientes { get; }
    string BarraOtras { get; }
    string BarraOtrasMenuTip { get; }
    string BarraTextoConFondo { get; }
    string BarraTextoConFondoTip { get; }
    string BarraTextoConFondoMin { get; }
    string BarraOrdenarAyuda { get; }
    string BarraOtrasTip(string lista);
    string BarraCopiarCerrar { get; }
    string BarraCopiar { get; }
    string BarraCopiarCerrarTip { get; }
    string BarraCopiarTip { get; }
    string BarraAyudaDeshacer { get; }
    string BarraAyudaAnterior { get; }
    string BarraAyudaHerramientas { get; }
    string BarraAyudaGrosor { get; }
    string BarraAyudaBorrar { get; }
    string BarraAlejarTip { get; }
    string BarraAcercarTip { get; }
    string BarraAjustar { get; }
    string BarraAjustarTip { get; }
    string BarraTamanoReal { get; }
    string BarraAjustes { get; }
    string BarraQuitarRecorte { get; }
    string BarraQuitarRecorteTip { get; }
    string BarraIdeas(int n);

    // ---- Lugar
    string LugarMoverTip { get; }
    string LugarVolverTip { get; }
    string LugarZoom(int pct);
    string LugarMas { get; }
    string LugarCopiarTip { get; }
    string LugarCerrarTip { get; }
    string LugarAbrirPestana { get; }
    string LugarGuardarComo { get; }
    string LugarColor { get; }
    string LugarColorTip(string nombre);
    string LugarColorNombre(string nombre);
    string LugarGrosorTip(double size);
    string LugarGrosorNombre(double size);
    string LugarTitulo(string app);
    string LugarElegirTitulo(string app);

    // ---- Pestañas
    string PestanasNoSePudoAbrir { get; }
    string PestanasYaNoEsta { get; }
    string PestanasTitulo(string app, DateTime creada, int pestanas);
    string PestanasCerrarTip { get; }
    string PestanasCerrarOtras { get; }
    string PestanasCerrarDerecha { get; }
    string PestanasCerrarTodas { get; }
    string PestanasMostrarExplorador { get; }
    string PestanasEliminarHistorial { get; }
    string PestanasEliminarTexto { get; }
    string PestanasMinimizar { get; }
    string PestanasMaximizar { get; }
    string PestanasRestaurar { get; }

    // ---- Recientes
    string RecientesTitulo { get; }
    string RecientesOcultarTip { get; }
    string RecientesConservarTip { get; }
    string RecientesEliminarTodas { get; }
    string RecientesEliminarTodasTip { get; }
    string RecientesVacio { get; }
    string RecientesEsta { get; }
    string RecientesFecha(DateTime t, bool abierta);
    string PestanasReabrirCerrada { get; }
    string RecientesEsLaActual { get; }
    string RecientesAbrirEsta { get; }
    string RecientesEliminarTitulo(int n);
    string RecientesEliminarTexto { get; }
    string RecientesFallaron(int n);
    string RecientesConservarUltimas(int n);
    string RecientesConservarTodas { get; }
    string RecientesOpcion(int n);

    // ---- Editor
    string EditorGuardado(DateTime t);
    string EditorErrorGuardar(string motivo);
    string EditorQuitarTitulo(int n);
    string EditorQuitarTexto { get; }
    string EditorQuitar { get; }
    string EditorQuitado(int n);
    string EditorRecorteAyuda { get; }
    string EditorSueltaAqui { get; }
    string EditorSueltaPestana { get; }
    string EditorNoSePudoAbrirImagen { get; }
    string EditorPx(double size);
    string EditorZoom(double pct);
    string EditorNoPortapapeles { get; }
    string EditorCopiadaConIdeas { get; }
    string EditorCopiada { get; }
    string EditorGuardadoEn(string ruta);
    string EditorFiltroGuardar { get; }
    string EditorNoSePudoGuardar { get; }

    // ---- Ideas
    string IdeasTitulo { get; }
    string IdeasCerrarTip { get; }
    string IdeasQuitarTip { get; }
    string IdeasArrastrarTip { get; }
    string IdeasGuia { get; }
    string IdeasAtajos { get; }
    string IdeasCampoTip { get; }
    string IdeasBotonTip { get; }
    string IdeasCopiarTexto { get; }
    string IdeasCopiarTextoTip { get; }
    string IdeasCopiadas { get; }
    string IdeasFantasmaTip { get; }
    string IdeasNumeroTip { get; }

    // ---- Buzón
    string BuzonTitulo(string app);
    string BuzonIntro { get; }
    string BuzonCopiarCaptura { get; }
    string BuzonSinCapturas { get; }
    string BuzonTituloCampo { get; }
    string BuzonTextoCampo { get; }
    string BuzonAbrirGitHub { get; }
    string BuzonAbrirGitHubTip { get; }
    string BuzonNoSePudoCopiar { get; }
    string BuzonNoSePudoCopiarTexto { get; }
    string BuzonNoSePudoAbrirNavegador { get; }
    string BuzonSinInstalar { get; }
    string BuzonLineaCaptura { get; }
    string BuzonCortado { get; }

    // ---- Fechas
    string FechaLarga(DateTime t);
    string FechaCorta(DateTime t);
    string FechaHaceUnMomento { get; }
    string FechaHaceMin(int n);
    string FechaHoy(DateTime t);
    string FechaAyer(DateTime t);
    string FechaDiaSemana(DateTime t);
    string FechaDiaHora(DateTime t);
    string FechaPestanaSemana(DateTime t);

    // ---- Diálogo
    string DialogoEntendido { get; }

    // ---- Intro
    string IntroBienvenida { get; }
    string IntroBienvenidaTexto { get; }
    string IntroIdiomaNota { get; }
    string IntroTemaNota { get; }
    string IntroModoTitulo { get; }
    string IntroModoTexto { get; }
    string IntroModoLugarDesc { get; }
    string IntroModoPestanasDesc { get; }
    string IntroInicioNota { get; }
    string IntroProbarTitulo { get; }
    string IntroProbarTexto { get; }
    /// <summary>{0} marca dónde van las teclas Win Shift S.</summary>
    string IntroPaso1 { get; }
    string IntroPaso1Nota { get; }
    string IntroPaso2 { get; }
    string IntroPaso2Nota { get; }
    /// <summary>{0} marca dónde van las teclas Ctrl C.</summary>
    string IntroPaso3 { get; }
    string IntroPaso3Nota { get; }
    string IntroOmitir { get; }
    string IntroAtras { get; }
    string IntroSiguiente { get; }
    string IntroProbarAhora { get; }
    string IntroEscenaIdea1 { get; }
    string IntroEscenaIdea2 { get; }
    /// <summary>Dos líneas, separadas con \n.</summary>
    string IntroEscenaAtajo { get; }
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
