// Textos de la interfaz en inglés. Mismo orden de bloques que TextosEs.cs.
sealed class TextosEn : ITextos
{
    public string Lang => "en";

    // ---- Común
    public string ComunCancelar => "Cancel";
    public string ComunCerrar => "Close";
    public string ComunAbrir => "Open";
    public string ComunSi => "Yes";
    public string ComunNo => "No";
    public string ComunElegido => "Selected";
    public string ComunSubtitulo => "visual notes for AI";
    public string ComunTeclaEspacio => "Space";
    public string ComunTeclaRetroceso => "Backspace";
    public string ComunTeclaSupr => "Del";
    public string ComunTeclaInsert => "Insert";
    public string ComunTeclaInicio => "Home";
    public string ComunTeclaFin => "End";
    public string ComunTeclaRePag => "PgUp";
    public string ComunTeclaAvPag => "PgDn";
    public string ComunTeclaNum(int n) => $"Num {n}";

    // ---- Bandeja
    public string BandejaRetomar => "Resume capture";
    public string BandejaHistorial => "View history…";
    public string BandejaAbrirPortapapeles => "Open image from clipboard";
    public string BandejaPausar => "Pause shortcuts";
    public string BandejaReanudar => "Resume shortcuts";
    public string BandejaIniciarConWindows => "Start with Windows";
    public string BandejaAjustes => "Settings…";
    public string BandejaSugerencia => "Send a suggestion…";
    public string BandejaSalir => "Quit";
    public string BandejaEnPausa => " (shortcuts paused)";
    public string BandejaActualizar => "Update Popete";
    public string BandejaCargando => "(loading…)";
    public string BandejaSinCapturas => "(no captures yet)";
    public string BandejaVerHistorialCompleto => "View full history…";
    public string BandejaFilaCaptura(DateTime t, int ancho, int alto, bool abierta) =>
        $"{t.ToString("MM/dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)}   ·   {ancho}×{alto}{(abierta ? "   (open)" : "")}";
    public string BandejaActivo => "Active. Capture with Print Screen or Win+Shift+S; click this icon to open Popete.";
    public string BandejaSnipFallo => "Popete couldn't take over Win+Shift+S or Print Screen: they still belong to Windows. To open those captures in Popete, turn on Settings › General › Also open captures from other tools.";
    public string BandejaAtajoOcupado(string atajo) => $"Another program already uses {atajo}, the Quick history shortcut. Pick another in Settings.";
    public string BandejaSinImagen => "There's no image on the clipboard.";
    public string BandejaVersionNueva => "There's a new version of Popete";
    public string BandejaVersionNuevaTexto => "Click here to update; Popete reopens by itself. It's also in the tray menu.";
    public string BandejaDescargando => "Downloading the new version…";

    // ---- Nueva captura
    public string CuentaEscCancela => "Esc to cancel";
    public string BandejaNuevaCaptura => "New capture";
    public string BandejaConRetraso => "New capture with delay";
    public string BandejaAbrirApp(string app) => $"Open {app}";
    public string RetrasoSegundos(int n) => $"In {n} seconds";
    public string PestanasNuevaPestanaTip => "New tab (Ctrl+N)";
    public string PestanaNuevaTitulo => "New";
    public string PestanaNuevaVentana(string app) => $"{app} — new tab";
    public string NuevaArrastra => "Drop an image here";
    public string NuevaFiltroImagenes => "Images";
    public string NuevaTomarCaptura => "Take a capture";
    public string NuevaAbrir => "Open…";
    public string NuevaPegar => "Paste from clipboard";
    public string NuevaConRetraso => "With delay";

    // ---- Ajustes
    public string AjustesIdioma => "Language";
    public string AjustesIdiomaSistema => "Same as Windows";
    public string AjustesIdiomaEspanol => "Español";
    public string AjustesIdiomaIngles => "English";
    public string AjustesIdiomaNota => "Applies to windows you open from now on. Restart Popete to see it everywhere.";
    public string AjustesReiniciar => "Restart Popete";
    public string AjustesTitulo(string app) => $"Settings — {app}";
    public string AjustesPaginaGeneral => "General";
    public string AjustesGeneralDesc => "How Popete looks and starts.";
    public string AjustesModoTrabajo => "Work mode";
    public string AjustesModoPestanas => "In tabs";
    public string AjustesModoLugar => "In place";
    public string AjustesModoFallo => "Popete couldn't take over Win+Shift+S or Print Screen: they still belong to Windows. To open those captures in Popete, turn on “Also open captures from other tools”.";
    public string AjustesModoNota => "Win+Shift+S and Print Screen open Popete's selection. In place: you annotate the capture right where it was, on the screen. In tabs: it opens in the editor.";
    public string AjustesCapturasDeOtras => "Also open captures from other tools";
    public string AjustesCapturasDeOtrasNota => "Snipping Tool, Print Screen with other apps, ShareX… and captures taken with an administrator window in front: Popete picks them up from the clipboard.";
    public string AjustesTema => "Theme";
    public string AjustesTemaClaro => "Light";
    public string AjustesTemaOscuro => "Dark";
    public string AjustesInicioNota => "Popete waits in the tray and opens the editor with each capture.";
    public string AjustesInicioBloqueado => "Windows has Popete turned off at sign-in. Turn it on in Settings › Apps › Startup.";
    public string AjustesPaginaDibujo => "Drawing";
    public string AjustesDibujoDesc => "How strokes start and behave in the editor.";
    public string AjustesGrosor => "Starting thickness";
    public string AjustesGrosorFino => "Thin";
    public string AjustesGrosorMedio => "Medium";
    public string AjustesGrosorGrueso => "Thick";
    public string AjustesRotar => "Change color after each stroke";
    public string AjustesRotarNota => "Red → yellow → green → blue → purple → orange. The highlighter: yellow → green → blue.";
    public string AjustesSeleccion => "Keep new drawings selected";
    public string AjustesSegundos(int n) => $"{n} s";
    public string AjustesSeleccionNota => "While it's selected, picking a color or thickness applies to it.";
    public string AjustesPaginaIdeas => "Notes";
    public string AjustesIdeasDesc => "The notes behind each number: they stay out of the image and are copied along with it.";
    public string AjustesEncabezado => "Notes header";
    public string AjustesEncabezadoNota => "Goes before the list when copying. Empty: just the list.";
    public string AjustesNumerar => "Numbered";
    public string AjustesNumerarConIdea => "Those with a note";
    public string AjustesTodos => "All";
    public string AjustesNumerarNota => "All: every stroke and text, with a note or not. Arrows that start from a stroke are never numbered.";
    public string AjustesTamanoNumeros => "Number size";
    public string AjustesTamanoNormal => "Normal";
    public string AjustesTamanoGrande => "Large";
    public string AjustesTamanoMuyGrande => "Extra large";
    public string AjustesTamanoEnorme => "Huge";
    public string AjustesPaginaCopiar => "Copy and save";
    public string AjustesCopiarDesc => "What happens when you finish with a capture.";
    public string AjustesCerrarAlCopiar => "Close the editor after copying";
    public string AjustesCerrarAlCopiarNota => "With Ctrl+C, right-click or the button. Ctrl+Enter always copies and closes.";
    public string AjustesCarpetaGuardar => "Folder for “Save”";
    public string AjustesCambiar => "Change…";
    public string AjustesCambiarTip => "Choose the folder";
    public string AjustesPaginaHistorial => "History";
    public string AjustesHistorialDesc => "The captures Popete keeps so you can pick them up again.";
    public string AjustesAtajo => "Quick history shortcut";
    public string AjustesAtajoAyuda => "Opens your captures from anywhere, even when Popete is only in the tray. Hold the modifiers and repeat the key to go down; release to open the chosen one.";
    public string AjustesAtajoCambiarTip => "Change the shortcut";
    public string AjustesAtajoQuitar => "Remove";
    public string AjustesAtajoQuitarTip => "Leave quick history without a shortcut";
    public string AjustesAtajoGrabando => "Press the shortcut…";
    public string AjustesAtajoNinguno => "No shortcut";
    public string AjustesAtajoOcupado => "Another program already uses this shortcut: pick another one.";
    public string AjustesAtajoGrabandoNota => "Use Ctrl or Alt, with Shift if you like. Esc cancels.";
    public string AjustesAtajoInvalido => "That shortcut won't work: use Ctrl or Alt (with Shift if you like) plus another key. Esc cancels.";
    public string AjustesConservar => "Keep the last";
    public string AjustesTodas => "All";
    public string AjustesConservarNota => "The oldest ones are deleted automatically. Open captures are never deleted.";
    public string AjustesCarpetaHistorial => "History folder";
    public string AjustesAbrirExplorador => "Open in File Explorer";
    public string AjustesPaginaActualizaciones => "Updates";
    public string AjustesActualizacionesDesc => "New versions come from the Microsoft Store.";
    public string AjustesUltimaRevision(DateTime t) => " · Last checked: " + (t.Date == DateTime.Today ? "today" : t.ToString("MMM d", T.Cultura)) + $" at {t:HH:mm}";
    public string AjustesVersionInstalada(string version) => $"Installed version: {version}";
    public string AjustesActNoStore => "This copy isn't from the Microsoft Store";
    public string AjustesActNoStoreDetalle(string instalada) => $"{instalada}. To update it, build it again from the source.";
    public string AjustesActBuscando => "Checking for updates…";
    public string AjustesActAlDia => "Popete is up to date";
    public string AjustesActHayNueva(string version) => $"A new version is available: {version}";
    public string AjustesActHayNuevaDetalle(string instalada) => $"{instalada}. When you update, Popete closes and opens again by itself; open captures are saved.";
    public string AjustesActDescargando => "Downloading the new version…";
    public string AjustesActDescargandoDetalle => "Popete will close and open again.";
    public string AjustesActFallo => "Couldn't reach the Microsoft Store";
    public string AjustesActFalloDetalle => "Check your internet connection and try again.";
    public string AjustesActNunca => "Haven't checked for updates yet";
    public string AjustesActActualizarAhora => "Update now";
    public string AjustesActActualizarAhoraTip => "Download and install the new version";
    public string AjustesActBuscar => "Check for updates";
    public string AjustesActBuscarTip => "Ask the Microsoft Store now";
    public string AjustesActAuto => "Check for updates automatically";
    public string AjustesActAutoNota => "Shortly after Popete opens and every 6 hours. If there's a new version, it tells you in the tray.";
    public string AjustesActStoreNota => "News and reviews for Popete";
    public string AjustesActStoreTip => "Popete's page in the Microsoft Store";
    public string AjustesPaginaAcerca => "About";
    public string AjustesSubtituloAcercaDe(string subtitulo) => $"{char.ToUpper(subtitulo[0])}{subtitulo[1..]}, on Windows";
    public string AjustesVersion => "Version";
    public string AjustesAutor => "Author";
    public string AjustesContacto => "Contact";
    public string AjustesInstalacion => "Installation";
    public string AjustesSinInstalar => "Not installed (built from source)";
    public string AjustesSistema => "System";
    public string AjustesDatos => "Popete data";
    public string AjustesCopiarInfo => "Copy info";
    public string AjustesCopiarInfoTip => "Version and system, to report a problem";
    public string AjustesCopiada => "Copied";
    public string AjustesNoSePudoCopiar => "Couldn't copy";
    public string AjustesNovedades => "What's new";
    public string AjustesNovedadesTip => "What's new in this version";
    public string AjustesSugerencia => "Send a suggestion";
    public string AjustesSugerenciaTip => "Opens a GitHub issue with your idea already written";
    public string AjustesVerIntro => "Show the introduction";
    public string AjustesVerIntroTip => "Getting started with Popete";
    public string AjustesVersionDesarrollo(string commit) => commit == null ? "development" : $"development (commit {commit})";

    // ---- Rápido
    public string RapidoTitulo(string app) => $"Quick history — {app}";
    public string RapidoEncabezado => "Quick history";
    public string RapidoAyudaSiguiente => "next";
    public string RapidoAyudaPegar => "paste";
    public string RapidoAyudaEditar => "edit";
    public string RapidoAyudaEliminar => "delete";
    public string RapidoAyudaCerrar => "close";
    public string RapidoArrastrar => "Drag to move the window";
    public string RapidoEliminarTip => "Delete from history (Del)";
    public string RapidoAbrir => "Open in Popete";
    public string RapidoAbrirTip => "Open in the editor to keep annotating (E)";
    public string RapidoAbiertaEnEditor => "It's open in the editor: close it to delete it";
    public string RapidoNoSePudoEliminar(string motivo) => "Couldn't delete: " + motivo;
    public string RapidoEliminada => "Capture deleted";
    public string RapidoNoQuedan => "No captures left in history.";
    public string RapidoNoSePudoCopiar => "Couldn't copy the capture to the clipboard.";
    public string RapidoNoSePudoArrastrar => "Couldn't prepare the capture for dragging.";
    public string RapidoDetalleFila(int ancho, int alto, bool abierta) => $"{ancho}×{alto}{(abierta ? " · open" : "")}";
    public string RapidoDetalleVista(DateTime t, int ancho, int alto, bool abierta) =>
        $"{FechaLarga(t)}   ·   {ancho}×{alto}{(abierta ? "   ·   open" : "")}";
    public string RapidoNombreArchivo(DateTime t) => $"Capture {t.ToString("yyyy-MM-dd HHmmss", System.Globalization.CultureInfo.InvariantCulture)}.png";

    // ---- Historial
    public string HistorialTitulo(string app) => $"History — {app}";
    public string HistorialActualizar => "Refresh";
    public string HistorialActualizarTip => "Reload the list";
    public string HistorialAbrirCarpeta => "Open folder";
    public string HistorialAbrirCarpetaTip => "Open the history folder in File Explorer";
    public string HistorialContador(int n) => n == 1 ? "1 capture" : $"{n} captures";
    public string HistorialVacio => "No captures yet. Take one with Print Screen or Win+Shift+S.";
    public string HistorialRetomar => "Resume";
    public string HistorialRetomarTip => "Open to keep editing";
    public string HistorialEliminar => "Delete";
    public string HistorialEliminarTip => "Delete from history";
    public string HistorialDobleClic => "Double-click to resume";
    public string HistorialAbiertaTitulo => "This capture is open";
    public string HistorialAbiertaTexto => "Close it before deleting it, or delete it with a right-click on its tab.";
    public string HistorialEliminarTitulo => "Delete this capture?";
    public string HistorialEliminarTexto => "It's removed from history along with its annotations, and this can't be undone.";
    public string HistorialNoSePudoEliminar => "Couldn't delete";
    public string HistorialFila(DateTime t, int ancho, int alto, bool abierta) =>
        $"{FechaCorta(t)}   ·   {ancho}×{alto}{(abierta ? "   ·   open" : "")}";

    // ---- Novedades
    public string NovedadesTitulo(string app) => $"What's new in {app}";
    public string NovedadesGlobo(string version) => $"Popete updated to version {version}";
    public string NovedadesGloboTexto => "Click here to see what's new. It's also in Settings › About.";

    // ---- Barra
    public string BarraSeleccionar => "Select";
    public string BarraSeleccionarAyuda => "click a stroke to change its color or thickness; Del deletes it";
    public string BarraLapiz => "Pen";
    public string BarraFlecha => "Arrow";
    public string BarraFlechaAyuda => "follows the mouse; nearly straight snaps straight; Shift: straight at 45°";
    public string BarraResaltador => "Highlighter";
    public string BarraLinea => "Line";
    public string BarraLineaAyuda => "Shift: at 45°";
    public string BarraRectangulo => "Rectangle";
    public string BarraRectanguloAyuda => "Shift: square";
    public string BarraOvalo => "Oval";
    public string BarraOvaloAyuda => "Shift: circle";
    public string BarraTexto => "Text";
    public string BarraBorrador => "Eraser";
    public string BarraBorradorAyuda => "erases whole strokes";
    public string BarraRecortar => "Crop";
    public string BarraRecortarAyuda => "drag the capture's edges; Enter or click it again to apply, Esc cancels";
    public string BarraPasarAOtras => "Move to More tools";
    public string BarraRestablecer => "Reset the toolbar";
    public string BarraRestablecerTip => "Select, pen, arrow, more, eraser and crop";
    public string BarraArrastrarTip => "\nDrag to move it · right-click: move it to More tools";
    public string BarraColorRojo => "Red";
    public string BarraColorAmarillo => "Yellow";
    public string BarraColorVerde => "Green";
    public string BarraColorAzul => "Blue";
    public string BarraColorMorado => "Purple";
    public string BarraColorNaranja => "Orange";
    public string BarraColorNegro => "Black";
    public string BarraColorBlanco => "White";
    public string BarraGrosorTip(string nombre, double size) => $"{nombre}: {size} px (− and + change the thickness)";
    public string BarraDeshacerTip => "Undo (Ctrl+Z)";
    public string BarraRehacerTip => "Redo (Ctrl+Y)";
    public string BarraQuitarAnotaciones => "Remove all annotations";
    public string BarraRecientesTip => "Recent captures (Ctrl+H)";
    public string BarraRecientes => "Recent captures";
    public string BarraOtras => "More tools";
    public string BarraOtrasMenuTip => "Right-click: put it on the toolbar";
    public string BarraTextoConFondo => "Text with background";
    public string BarraTextoConFondoTip => "For new texts and selected texts";
    public string BarraTextoConFondoMin => "text with background";
    public string BarraOrdenarAyuda => "Drag the toolbar buttons to reorder them.\nRight-click a tool: move it to the toolbar or to the menu.";
    public string BarraOtrasTip(string lista) => $"More tools: {lista}\nDrag to move it";
    public string BarraCopiarCerrar => "Copy and close";
    public string BarraCopiar => "Copy";
    public string BarraCopiarCerrarTip => "Copy and close (Ctrl+C, Ctrl+Enter or right-click on the capture)";
    public string BarraCopiarTip => "Copy (Ctrl+C or right-click on the capture; Ctrl+Enter copies and closes)";
    public string BarraAyudaDeshacer => "Undo";
    public string BarraAyudaAnterior => "Previous tool";
    public string BarraAyudaHerramientas => "Tools";
    public string BarraAyudaGrosor => "Thickness";
    public string BarraAyudaBorrar => "Delete selection";
    public string BarraAlejarTip => "Zoom out (Ctrl+−)";
    public string BarraAcercarTip => "Zoom in (Ctrl++)";
    public string BarraAjustar => "Fit";
    public string BarraAjustarTip => "Fit to window (Ctrl+0)";
    public string BarraTamanoReal => "Actual size";
    public string BarraAjustes => "Settings";
    public string BarraQuitarRecorte => "Remove crop";
    public string BarraQuitarRecorteTip => "Back to the full capture (can be undone)";
    public string BarraIdeas(int n) => n == 1 ? "1 note" : $"{n} notes";

    // ---- Lugar
    public string LugarMoverTip => "Drag to move the toolbar";
    public string LugarVolverTip => "Back to actual size, in place (Ctrl+0)";
    public string LugarZoom(int pct) => $"{pct}%";
    public string LugarMas => "More options";
    public string LugarCopiarTip => "Copy and close (Ctrl+Enter, right-click on the capture or click outside)";
    public string LugarCerrarTip => "Close without copying (Esc)";
    public string LugarAbrirPestana => "Open in a tab";
    public string LugarGuardarComo => "Save as…";
    public string LugarColor => "Color";
    public string LugarColorTip(string nombre) => $"{nombre} (click to see all colors)";
    public string LugarColorNombre(string nombre) => $"Color: {nombre}";
    public string LugarGrosorTip(double size) => $"Thickness: {size} px (click to see all three; keys − and +)";
    public string LugarGrosorNombre(double size) => $"Thickness: {size} px";
    public string LugarTitulo(string app) => $"{app} — in-place capture";
    public string LugarElegirTitulo(string app) => $"{app} — pick the capture";

    // ---- Pestañas
    public string PestanasNoSePudoAbrir => "Couldn't open the capture";
    public string PestanasYaNoEsta => "It's no longer in history.";
    public string PestanasTitulo(string app, DateTime creada, int pestanas) => $"{app} — capture from {FechaCorta(creada)}" + (pestanas > 1 ? $" ({pestanas} tabs)" : "");
    public string PestanasCerrarTip => "Close (Ctrl+W)";
    public string PestanasCerrarOtras => "Close others";
    public string PestanasCerrarDerecha => "Close tabs to the right";
    public string PestanasCerrarTodas => "Close all";
    public string PestanasReabrirCerrada => "Reopen closed tab";
    public string PestanasMostrarExplorador => "Show in File Explorer";
    public string PestanasEliminarHistorial => "Delete from history…";
    public string PestanasEliminarTexto => "The tab is closed and the capture is removed from history along with its annotations. This can't be undone.";
    public string PestanasMinimizar => "Minimize";
    public string PestanasMaximizar => "Maximize";
    public string PestanasRestaurar => "Restore";

    // ---- Recientes
    public string RecientesTitulo => "Recent captures";
    public string RecientesOcultarTip => "Hide (Ctrl+H)";
    public string RecientesConservarTip => "How many captures are kept; the oldest are deleted automatically";
    public string RecientesEliminarTodas => "Delete all";
    public string RecientesEliminarTodasTip => "Delete from history every capture that isn't open";
    public string RecientesVacio => "No other captures in history yet.";
    public string RecientesEsta => "This capture";
    public string RecientesFecha(DateTime t, bool abierta) => $"{FechaDiaHora(t)}{(abierta ? " · open" : "")}";
    public string RecientesEsLaActual => "This is the capture you're editing";
    public string RecientesAbrirEsta => "Open this capture";
    public string RecientesEliminarTitulo(int n) => n == 1 ? "Delete 1 capture?" : $"Delete {n} captures?";
    public string RecientesEliminarTexto => "They're removed from history along with their annotations, and this can't be undone. Open ones are kept.";
    public string RecientesFallaron(int n) => $"Couldn't delete {n} captures.";
    public string RecientesConservarUltimas(int n) => $"Keep the last {n} ▾";
    public string RecientesConservarTodas => "Keep all ▾";
    public string RecientesOpcion(int n) => n > 0 ? $"The last {n}" : "All (no limit)";

    // ---- Editor
    public string EditorGuardado(DateTime t) => $"Saved to history {t:HH:mm:ss}";
    public string EditorErrorGuardar(string motivo) => "Couldn't save: " + motivo;
    public string EditorQuitarTitulo(int n) => n == 1 ? "Remove the annotation?" : $"Remove {n} annotations?";
    public string EditorQuitarTexto => "All strokes and text on this capture are deleted. Ctrl+Z undoes it.";
    public string EditorQuitar => "Remove";
    public string EditorQuitado(int n) => n == 1 ? "Annotation removed · Ctrl+Z brings it back" : $"{n} annotations removed · Ctrl+Z brings them back";
    public string EditorRecorteAyuda => "Drag the edges or corners · Enter applies · Esc cancels";
    public string EditorSueltaAqui => "Drop to open the image here";
    public string EditorSueltaPestana => "Drop to open the image in another tab";
    public string EditorNoSePudoAbrirImagen => "Couldn't open that image.";
    public string EditorPx(double size) => $"{size} px";
    public string EditorZoom(double pct) => $"{pct}%";
    public string EditorNoPortapapeles => "Couldn't access the clipboard. Try again.";
    public string EditorCopiadaConIdeas => "✓ Image and notes copied (in Claude Code: Ctrl+V pastes the notes and Alt+V the image)";
    public string EditorCopiada => "✓ Annotated image copied to the clipboard";
    public string EditorGuardadoEn(string ruta) => $"✓ Saved to {ruta}";
    public string EditorFiltroGuardar => "PNG image (*.png)|*.png|JPEG image (*.jpg)|*.jpg";
    public string EditorNoSePudoGuardar => "Couldn't save";

    // ---- Ideas
    public string IdeasTitulo => "Note";
    public string IdeasCerrarTip => "Close (what you typed is kept)";
    public string IdeasQuitarTip => "Remove the note (Ctrl+Z brings it back)";
    public string IdeasArrastrarTip => "Drag to move it";
    public string IdeasGuia => "What do you want to say about it…";
    public string IdeasAtajos => "Enter saves · Shift+Enter, new line · Esc closes";
    public string IdeasCampoTip => "Not shown in the image: it's copied along with it";
    public string IdeasBotonTip => "This capture's notes: jump to one or copy the text";
    public string IdeasCopiarTexto => "Copy text";
    public string IdeasCopiarTextoTip => "Only the text of the notes, with the heading from Settings";
    public string IdeasCopiadas => "✓ Notes copied to the clipboard";
    public string IdeasFantasmaTip => "Click to write its note · no note, no number";
    public string IdeasNumeroTip => "Click to write its note · drag to move the number · double-click: back in place";

    // ---- Buzón
    public string BuzonTitulo(string app) => $"Send a suggestion — {app}";
    public string BuzonIntro => "GitHub opens with your suggestion already written: review it and click “Submit new issue”. You need a GitHub account. Suggestions are public.";
    public string BuzonCopiarCaptura => "Copy the latest capture to paste it into GitHub with Ctrl+V (it will be public)";
    public string BuzonSinCapturas => "No captures in history yet";
    public string BuzonTituloCampo => "Title";
    public string BuzonTextoCampo => "What would you like Popete to change or have?";
    public string BuzonAbrirGitHub => "Open in GitHub";
    public string BuzonAbrirGitHubTip => "Opens the issue in your browser so you can send it (Ctrl+Enter)";
    public string BuzonNoSePudoCopiar => "Couldn't copy the capture";
    public string BuzonNoSePudoCopiarTexto => "The suggestion still opens; you can attach the image by hand in GitHub.";
    public string BuzonNoSePudoAbrirNavegador => "Couldn't open the browser";
    public string BuzonSinInstalar => "not installed";
    public string BuzonLineaCaptura => "**Capture:** (paste it here with Ctrl+V)";
    public string BuzonCortado => "\n\n(The text was too long for the link and was cut off: keep writing here.)";

    // ---- Fechas
    static readonly System.Globalization.CultureInfo Cult = new System.Globalization.CultureInfo("en");
    public string FechaLarga(DateTime t)
    {
        var s = t.ToString("dddd, MMMM d, HH:mm", Cult);
        return s.Length == 0 ? s : char.ToUpper(s[0], Cult) + s[1..];
    }
    public string FechaCorta(DateTime t) => t.ToString("MM/dd/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
    public string FechaHaceUnMomento => "Just now";
    public string FechaHaceMin(int n) => $"{n} min ago";
    public string FechaHoy(DateTime t) => $"Today {t.ToString("HH:mm", Cult)}";
    public string FechaAyer(DateTime t) => $"Yesterday {t.ToString("HH:mm", Cult)}";
    public string FechaDiaSemana(DateTime t)
    {
        var s = t.ToString("dddd HH:mm", Cult);
        return s.Length == 0 ? s : char.ToUpper(s[0], Cult) + s[1..];
    }
    public string FechaDiaHora(DateTime t) => t.ToString("MM/dd HH:mm", System.Globalization.CultureInfo.InvariantCulture);
    public string FechaPestanaSemana(DateTime t)
    {
        var s = t.ToString("ddd", Cult).TrimEnd('.');
        return (s.Length == 0 ? s : char.ToUpper(s[0], Cult) + s[1..]) + t.ToString(" HH:mm", Cult);
    }

    // ---- Diálogo
    public string DialogoEntendido => "Got it";

    // ---- Intro
    public string IntroBienvenida => "Welcome";
    public string IntroBienvenidaTexto => "Popete helps you explain what you see to AI: mark up the screen, write a note on each number and paste it all into your chat.";
    public string IntroIdiomaNota => "Chosen to match your Windows";
    public string IntroTemaNota => "Change it later in Settings";
    public string IntroModoTitulo => "Choose how to capture";
    public string IntroModoTexto => "You can change it later in Settings › General.";
    public string IntroModoLugarDesc => "Mark up the capture right where it was.";
    public string IntroModoPestanasDesc => "Each capture opens in the editor.";
    public string IntroInicioNota => "Popete waits in the tray when you turn on your PC";
    public string IntroProbarTitulo => "Try it now";
    public string IntroProbarTexto => "It takes ten seconds.";
    public string IntroPaso1 => "Press {0} and choose an area";
    public string IntroPaso1Nota => "The capture stays in place, ready to mark up";
    public string IntroPaso2 => "Mark something and write a note";
    public string IntroPaso2Nota => "Each note gets its own number";
    public string IntroPaso3 => "Copy with {0} and paste into your AI chat";
    public string IntroPaso3Nota => "The image and your notes go together";
    public string IntroOmitir => "Skip";
    public string IntroAtras => "Back";
    public string IntroSiguiente => "Next";
    public string IntroProbarAhora => "Try it now";
    public string IntroEscenaIdea1 => "Why am I being charged for this service?";
    public string IntroEscenaIdea2 => "Does this include the discount?";
    public string IntroEscenaAtajo => "The same shortcut as always.\nPopete takes care of the rest.";
}
