// Textos de la interfaz en español (los de siempre). Mismo orden de bloques que TextosEn.cs.
sealed class TextosEs : ITextos
{
    public string Lang => "es";

    // ---- Común
    public string ComunCancelar => "Cancelar";
    public string ComunCerrar => "Cerrar";
    public string ComunAbrir => "Abrir";
    public string ComunSi => "Sí";
    public string ComunNo => "No";
    public string ComunElegido => "Elegido";
    public string ComunSubtitulo => "notas visuales para la IA";
    public string ComunTeclaEspacio => "Espacio";
    public string ComunTeclaRetroceso => "Retroceso";
    public string ComunTeclaSupr => "Supr";
    public string ComunTeclaInsert => "Insert";
    public string ComunTeclaInicio => "Inicio";
    public string ComunTeclaFin => "Fin";
    public string ComunTeclaRePag => "RePág";
    public string ComunTeclaAvPag => "AvPág";
    public string ComunTeclaNum(int n) => $"Num {n}";

    // ---- Bandeja
    public string BandejaRetomar => "Retomar captura";
    public string BandejaHistorial => "Ver historial…";
    public string BandejaAbrirPortapapeles => "Abrir imagen del portapapeles";
    public string BandejaPausar => "Pausar atajos";
    public string BandejaReanudar => "Reanudar atajos";
    public string BandejaIniciarConWindows => "Iniciar con Windows";
    public string BandejaAjustes => "Ajustes…";
    public string BandejaSugerencia => "Enviar una sugerencia…";
    public string BandejaSalir => "Salir";
    public string BandejaEnPausa => " (atajos en pausa)";
    public string BandejaActualizar => "Actualizar Popete";
    public string BandejaCargando => "(cargando…)";
    public string BandejaSinCapturas => "(sin capturas todavía)";
    public string BandejaVerHistorialCompleto => "Ver historial completo…";
    public string BandejaFilaCaptura(DateTime t, int ancho, int alto, bool abierta) =>
        $"{t:dd/MM HH:mm}   ·   {ancho}×{alto}{(abierta ? "   (abierta)" : "")}";
    public string BandejaActivo => "Activo. Captura con Impr Pant o Win+Shift+S; un clic en este ícono abre Popete.";
    public string BandejaSnipFallo => "No se pudo tomar Win+Shift+S ni Impr Pant: siguen siendo de Windows. Para abrir esas capturas en Popete, enciende Ajustes › General › Abrir también las capturas de otras herramientas.";
    public string BandejaAtajoOcupado(string atajo) => $"Otro programa ya usa {atajo}, el atajo del historial rápido. Elige otro en Ajustes.";
    public string BandejaSinImagen => "No hay ninguna imagen en el portapapeles.";
    public string BandejaVersionNueva => "Hay una versión nueva de Popete";
    public string BandejaVersionNuevaTexto => "Haz clic aquí para actualizar; Popete se vuelve a abrir solo. También está en el menú de la bandeja.";
    public string BandejaDescargando => "Descargando la versión nueva…";

    // ---- Nueva captura
    public string CuentaEscCancela => "Esc para cancelar";
    public string BandejaNuevaCaptura => "Nueva captura";
    public string BandejaConRetraso => "Nueva captura con retraso";
    public string BandejaAbrirApp(string app) => $"Abrir {app}";
    public string RetrasoSegundos(int n) => $"En {n} segundos";
    public string PestanasNuevaPestanaTip => "Nueva pestaña (Ctrl+N)";
    public string PestanaNuevaTitulo => "Nueva";
    public string PestanaNuevaVentana(string app) => $"{app} — pestaña nueva";
    public string NuevaArrastra => "Arrastra una imagen aquí";
    public string NuevaFiltroImagenes => "Imágenes";
    public string NuevaTomarCaptura => "Tomar captura";
    public string NuevaAbrir => "Abrir…";
    public string NuevaPegar => "Pegar del portapapeles";
    public string NuevaConRetraso => "Con retraso";

    // ---- Ajustes
    public string AjustesIdioma => "Idioma";
    public string AjustesIdiomaSistema => "Como Windows";
    public string AjustesIdiomaEspanol => "Español";
    public string AjustesIdiomaIngles => "English";
    public string AjustesIdiomaNota => "Se aplica a las ventanas que abras desde ahora. Reinicia Popete para verlo en todo.";
    public string AjustesReiniciar => "Reiniciar Popete";
    public string AjustesTitulo(string app) => $"Ajustes — {app}";
    public string AjustesPaginaGeneral => "General";
    public string AjustesGeneralDesc => "Apariencia y arranque de Popete.";
    public string AjustesModoTrabajo => "Modo de trabajo";
    public string AjustesModoPestanas => "En pestañas";
    public string AjustesModoLugar => "En el lugar";
    public string AjustesModoFallo => "No se pudo tomar Win+Shift+S ni Impr Pant: siguen siendo de Windows. Para abrir esas capturas en Popete, enciende «Abrir también las capturas de otras herramientas».";
    public string AjustesModoNota => "Win+Shift+S e Impr Pant abren la selección de Popete. En el lugar: la captura se anota donde estaba, sobre la pantalla. En pestañas: se abre en el editor.";
    public string AjustesCapturasDeOtras => "Abrir también las capturas de otras herramientas";
    public string AjustesCapturasDeOtrasNota => "Recortes, Impr Pant con otras apps, ShareX… y las capturas hechas con una ventana de administrador al frente: Popete las toma del portapapeles.";
    public string AjustesTema => "Tema";
    public string AjustesTemaClaro => "Claro";
    public string AjustesTemaOscuro => "Oscuro";
    public string AjustesInicioNota => "Popete espera en la bandeja y abre el editor con cada captura.";
    public string AjustesInicioBloqueado => "Windows tiene a Popete desactivado al iniciar sesión. Actívalo en Configuración › Aplicaciones › Inicio.";
    public string AjustesPaginaDibujo => "Dibujo";
    public string AjustesDibujoDesc => "Cómo empiezan y se comportan los trazos en el editor.";
    public string AjustesGrosor => "Grosor inicial";
    public string AjustesGrosorFino => "Fino";
    public string AjustesGrosorMedio => "Medio";
    public string AjustesGrosorGrueso => "Grueso";
    public string AjustesRotar => "Cambiar de color después de cada trazo";
    public string AjustesRotarNota => "Rojo → amarillo → verde → azul → morado → naranja. El resaltador: amarillo → verde → azul.";
    public string AjustesSeleccion => "Lo recién dibujado queda seleccionado";
    public string AjustesSegundos(int n) => $"{n} s";
    public string AjustesSeleccionNota => "Mientras está seleccionado, elegir color o grosor se le aplica.";
    public string AjustesPaginaIdeas => "Ideas";
    public string AjustesIdeasDesc => "Las notas de cada número: no salen en la imagen y se copian junto a ella.";
    public string AjustesEncabezado => "Encabezado de las ideas";
    public string AjustesEncabezadoNota => "Va antes de la lista al copiar. Vacío: solo la lista.";
    public string AjustesNumerar => "Llevan número";
    public string AjustesNumerarConIdea => "Los que tienen idea";
    public string AjustesTodos => "Todos";
    public string AjustesNumerarNota => "Todos: cada trazo y texto, con idea o sin ella. Las flechas que salen de un trazo nunca llevan número.";
    public string AjustesTamanoNumeros => "Tamaño de los números";
    public string AjustesTamanoNormal => "Normal";
    public string AjustesTamanoGrande => "Grande";
    public string AjustesTamanoMuyGrande => "Muy grande";
    public string AjustesTamanoEnorme => "Enorme";
    public string AjustesPaginaCopiar => "Copiar y guardar";
    public string AjustesCopiarDesc => "Qué pasa al terminar con una captura.";
    public string AjustesCerrarAlCopiar => "Cerrar el editor al copiar";
    public string AjustesCerrarAlCopiarNota => "Con Ctrl+C, el clic derecho o el botón. Ctrl+Enter copia y cierra siempre.";
    public string AjustesCarpetaGuardar => "Carpeta para «Guardar»";
    public string AjustesCambiar => "Cambiar…";
    public string AjustesCambiarTip => "Elegir la carpeta";
    public string AjustesPaginaHistorial => "Historial";
    public string AjustesHistorialDesc => "Las capturas que Popete guarda para retomarlas.";
    public string AjustesAtajo => "Atajo del historial rápido";
    public string AjustesAtajoAyuda => "Abre las capturas desde cualquier lugar, aunque Popete esté solo en la bandeja. Mantén los modificadores y repite la tecla para bajar; al soltar se abre la elegida.";
    public string AjustesAtajoCambiarTip => "Cambiar la combinación";
    public string AjustesAtajoQuitar => "Quitar";
    public string AjustesAtajoQuitarTip => "Dejar el historial rápido sin atajo";
    public string AjustesAtajoGrabando => "Presiona la combinación…";
    public string AjustesAtajoNinguno => "Sin atajo";
    public string AjustesAtajoOcupado => "Otro programa ya usa esta combinación: elige otra.";
    public string AjustesAtajoGrabandoNota => "Usa Ctrl o Alt, con Shift si quieres. Esc cancela.";
    public string AjustesAtajoInvalido => "Esa combinación no sirve: usa Ctrl o Alt (con Shift si quieres) y otra tecla. Esc cancela.";
    public string AjustesConservar => "Conservar las últimas";
    public string AjustesTodas => "Todas";
    public string AjustesConservarNota => "Las más viejas se eliminan solas. Las capturas abiertas nunca se eliminan.";
    public string AjustesCarpetaHistorial => "Carpeta del historial";
    public string AjustesAbrirExplorador => "Abrir en el Explorador";
    public string AjustesPaginaActualizaciones => "Actualizaciones";
    public string AjustesActualizacionesDesc => "Las versiones nuevas llegan desde la Microsoft Store.";
    public string AjustesUltimaRevision(DateTime t) => " · Última revisión: " + (t.Date == DateTime.Today ? "hoy" : t.ToString("d MMM", T.Cultura)) + $" a las {t:HH:mm}";
    public string AjustesVersionInstalada(string version) => $"Versión instalada: {version}";
    public string AjustesActNoStore => "Esta copia no viene de la Microsoft Store";
    public string AjustesActNoStoreDetalle(string instalada) => $"{instalada}. Se actualiza compilándola de nuevo desde el código.";
    public string AjustesActBuscando => "Buscando actualizaciones…";
    public string AjustesActAlDia => "Popete está al día";
    public string AjustesActHayNueva(string version) => $"Hay una versión nueva: {version}";
    public string AjustesActHayNuevaDetalle(string instalada) => $"{instalada}. Al actualizar, Popete se cierra y se vuelve a abrir solo; las capturas abiertas quedan guardadas.";
    public string AjustesActDescargando => "Descargando la versión nueva…";
    public string AjustesActDescargandoDetalle => "Popete se va a cerrar y volver a abrir.";
    public string AjustesActFallo => "No se pudo consultar la Microsoft Store";
    public string AjustesActFalloDetalle => "Revisa la conexión a internet e intenta de nuevo.";
    public string AjustesActNunca => "Todavía no se buscaron actualizaciones";
    public string AjustesActActualizarAhora => "Actualizar ahora";
    public string AjustesActActualizarAhoraTip => "Descargar e instalar la versión nueva";
    public string AjustesActBuscar => "Buscar actualizaciones";
    public string AjustesActBuscarTip => "Preguntarle ahora a la Microsoft Store";
    public string AjustesActAuto => "Buscar actualizaciones automáticamente";
    public string AjustesActAutoNota => "Al rato de abrir Popete y cada 6 horas. Si hay una versión nueva, avisa en la bandeja.";
    public string AjustesActStoreNota => "Novedades y reseñas de Popete";
    public string AjustesActStoreTip => "La página de Popete en la Microsoft Store";
    public string AjustesPaginaAcerca => "Acerca de";
    public string AjustesSubtituloAcercaDe(string subtitulo) => $"{char.ToUpper(subtitulo[0])}{subtitulo[1..]}, en Windows";
    public string AjustesVersion => "Versión";
    public string AjustesAutor => "Autor";
    public string AjustesContacto => "Contacto";
    public string AjustesInstalacion => "Instalación";
    public string AjustesSinInstalar => "Sin instalar (compilada desde el código)";
    public string AjustesSistema => "Sistema";
    public string AjustesDatos => "Datos de Popete";
    public string AjustesCopiarInfo => "Copiar información";
    public string AjustesCopiarInfoTip => "Versión y sistema, para reportar un problema";
    public string AjustesCopiada => "Copiada";
    public string AjustesNoSePudoCopiar => "No se pudo copiar";
    public string AjustesNovedades => "Novedades";
    public string AjustesNovedadesTip => "Lo nuevo de esta versión";
    public string AjustesSugerencia => "Enviar una sugerencia";
    public string AjustesSugerenciaTip => "Abre un issue en GitHub con tu idea ya escrita";
    public string AjustesVerIntro => "Ver la introducción";
    public string AjustesVerIntroTip => "Los primeros pasos con Popete";
    public string AjustesVersionDesarrollo(string commit) => commit == null ? "desarrollo" : $"desarrollo (commit {commit})";

    // ---- Rápido
    public string RapidoTitulo(string app) => $"Historial rápido — {app}";
    public string RapidoEncabezado => "Historial rápido";
    public string RapidoAyudaSiguiente => "siguiente";
    public string RapidoAyudaPegar => "pegar";
    public string RapidoAyudaEditar => "editar";
    public string RapidoAyudaEliminar => "eliminar";
    public string RapidoAyudaCerrar => "cerrar";
    public string RapidoArrastrar => "Arrastra para mover la ventana";
    public string RapidoEliminarTip => "Eliminar del historial (Supr)";
    public string RapidoAbrir => "Abrir en Popete";
    public string RapidoAbrirTip => "Abrir en el editor para seguir anotando (E)";
    public string RapidoAbiertaEnEditor => "Está abierta en el editor: ciérrala para eliminarla";
    public string RapidoNoSePudoEliminar(string motivo) => "No se pudo eliminar: " + motivo;
    public string RapidoEliminada => "Se eliminó la captura";
    public string RapidoNoQuedan => "No quedan capturas en el historial.";
    public string RapidoNoSePudoCopiar => "No se pudo copiar la captura al portapapeles.";
    public string RapidoNoSePudoArrastrar => "No se pudo preparar la captura para arrastrarla.";
    public string RapidoDetalleFila(int ancho, int alto, bool abierta) => $"{ancho}×{alto}{(abierta ? " · abierta" : "")}";
    public string RapidoDetalleVista(DateTime t, int ancho, int alto, bool abierta) =>
        $"{FechaLarga(t)}   ·   {ancho}×{alto}{(abierta ? "   ·   abierta" : "")}";
    public string RapidoNombreArchivo(DateTime t) => $"Captura {t:yyyy-MM-dd HHmmss}.png";

    // ---- Historial
    public string HistorialTitulo(string app) => $"Historial — {app}";
    public string HistorialActualizar => "Actualizar";
    public string HistorialActualizarTip => "Recargar la lista";
    public string HistorialAbrirCarpeta => "Abrir carpeta";
    public string HistorialAbrirCarpetaTip => "Abrir la carpeta del historial en el Explorador";
    public string HistorialContador(int n) => n == 1 ? "1 captura" : $"{n} capturas";
    public string HistorialVacio => "Todavía no hay capturas. Toma una con Impr Pant o Win+Shift+S.";
    public string HistorialRetomar => "Retomar";
    public string HistorialRetomarTip => "Abrir para seguir editando";
    public string HistorialEliminar => "Eliminar";
    public string HistorialEliminarTip => "Eliminar del historial";
    public string HistorialDobleClic => "Doble clic para retomar";
    public string HistorialAbiertaTitulo => "Esta captura está abierta";
    public string HistorialAbiertaTexto => "Ciérrala antes de eliminarla, o elimínala con el clic derecho en su pestaña.";
    public string HistorialEliminarTitulo => "¿Eliminar esta captura?";
    public string HistorialEliminarTexto => "Se borra del historial con sus anotaciones, y no se puede deshacer.";
    public string HistorialNoSePudoEliminar => "No se pudo eliminar";
    public string HistorialFila(DateTime t, int ancho, int alto, bool abierta) =>
        $"{FechaCorta(t)}   ·   {ancho}×{alto}{(abierta ? "   ·   abierta" : "")}";

    // ---- Novedades
    public string NovedadesTitulo(string app) => $"Novedades de {app}";
    public string NovedadesGlobo(string version) => $"Popete se actualizó a la versión {version}";
    public string NovedadesGloboTexto => "Haz clic aquí para ver las novedades. También están en Ajustes › Acerca de.";

    // ---- Barra
    public string BarraSeleccionar => "Seleccionar";
    public string BarraSeleccionarAyuda => "clic en un trazo para cambiarle color o grosor; Supr lo borra";
    public string BarraLapiz => "Lápiz";
    public string BarraFlecha => "Flecha";
    public string BarraFlechaAyuda => "sigue el mouse; casi recta se endereza; Shift: recta a 45°";
    public string BarraResaltador => "Resaltador";
    public string BarraLinea => "Línea";
    public string BarraLineaAyuda => "Shift: a 45°";
    public string BarraRectangulo => "Rectángulo";
    public string BarraRectanguloAyuda => "Shift: cuadrado";
    public string BarraOvalo => "Óvalo";
    public string BarraOvaloAyuda => "Shift: círculo";
    public string BarraTexto => "Texto";
    public string BarraBorrador => "Borrador";
    public string BarraBorradorAyuda => "borra trazos completos";
    public string BarraRecortar => "Recortar";
    public string BarraRecortarAyuda => "arrastra los bordes de la captura; Enter o volver a tocarla aplica, Esc cancela";
    public string BarraPasarAOtras => "Pasar a Otras herramientas";
    public string BarraRestablecer => "Restablecer la barra";
    public string BarraRestablecerTip => "Selección, lápiz, flecha, otras, borrador y recortar";
    public string BarraArrastrarTip => "\nArrastra para cambiarla de lugar · clic derecho: pasarla a Otras herramientas";
    public string BarraColorRojo => "Rojo";
    public string BarraColorAmarillo => "Amarillo";
    public string BarraColorVerde => "Verde";
    public string BarraColorAzul => "Azul";
    public string BarraColorMorado => "Morado";
    public string BarraColorNaranja => "Naranja";
    public string BarraColorNegro => "Negro";
    public string BarraColorBlanco => "Blanco";
    public string BarraGrosorTip(string nombre, double size) => $"{nombre}: {size} px (− y + cambian el grosor)";
    public string BarraDeshacerTip => "Deshacer (Ctrl+Z)";
    public string BarraRehacerTip => "Rehacer (Ctrl+Y)";
    public string BarraQuitarAnotaciones => "Quitar todas las anotaciones";
    public string BarraRecientesTip => "Capturas recientes (Ctrl+H)";
    public string BarraRecientes => "Capturas recientes";
    public string BarraOtras => "Otras herramientas";
    public string BarraOtrasMenuTip => "Clic derecho: ponerla en la barra";
    public string BarraTextoConFondo => "Texto con fondo";
    public string BarraTextoConFondoTip => "Para los textos nuevos y los textos seleccionados";
    public string BarraTextoConFondoMin => "texto con fondo";
    public string BarraOrdenarAyuda => "Arrastra los botones de la barra para ordenarlos.\nClic derecho en una herramienta: pasarla a la barra o al menú.";
    public string BarraOtrasTip(string lista) => $"Otras herramientas: {lista}\nArrastra para cambiarlo de lugar";
    public string BarraCopiarCerrar => "Copiar y cerrar";
    public string BarraCopiar => "Copiar";
    public string BarraCopiarCerrarTip => "Copiar y cerrar (Ctrl+C, Ctrl+Enter o clic derecho en la captura)";
    public string BarraCopiarTip => "Copiar (Ctrl+C o clic derecho en la captura; Ctrl+Enter copia y cierra)";
    public string BarraAyudaDeshacer => "Deshacer";
    public string BarraAyudaAnterior => "Herramienta anterior";
    public string BarraAyudaHerramientas => "Herramientas";
    public string BarraAyudaGrosor => "Grosor";
    public string BarraAyudaBorrar => "Borrar selección";
    public string BarraAlejarTip => "Alejar (Ctrl+−)";
    public string BarraAcercarTip => "Acercar (Ctrl++)";
    public string BarraAjustar => "Ajustar";
    public string BarraAjustarTip => "Ajustar a la ventana (Ctrl+0)";
    public string BarraTamanoReal => "Tamaño real";
    public string BarraAjustes => "Ajustes";
    public string BarraQuitarRecorte => "Quitar recorte";
    public string BarraQuitarRecorteTip => "Volver a la captura completa (se puede deshacer)";
    public string BarraIdeas(int n) => n == 1 ? "1 idea" : $"{n} ideas";

    // ---- Lugar
    public string LugarMoverTip => "Arrastra para mover la barra";
    public string LugarVolverTip => "Volver al tamaño real, en su lugar (Ctrl+0)";
    public string LugarZoom(int pct) => $"{pct} %";
    public string LugarMas => "Más opciones";
    public string LugarCopiarTip => "Copiar y cerrar (Ctrl+Enter, clic derecho en la captura o clic fuera)";
    public string LugarCerrarTip => "Cerrar sin copiar (Esc)";
    public string LugarAbrirPestana => "Abrir en pestaña";
    public string LugarGuardarComo => "Guardar como…";
    public string LugarColor => "Color";
    public string LugarColorTip(string nombre) => $"{nombre} (clic para ver todos los colores)";
    public string LugarColorNombre(string nombre) => $"Color: {nombre}";
    public string LugarGrosorTip(double size) => $"Grosor: {size} px (clic para ver los tres; teclas − y +)";
    public string LugarGrosorNombre(double size) => $"Grosor: {size} px";
    public string LugarTitulo(string app) => $"{app} — captura en el lugar";
    public string LugarElegirTitulo(string app) => $"{app} — elegir la captura";

    // ---- Pestañas
    public string PestanasNoSePudoAbrir => "No se pudo abrir la captura";
    public string PestanasYaNoEsta => "Ya no está en el historial.";
    public string PestanasTitulo(string app, DateTime creada, int pestanas) => $"{app} — captura del {FechaCorta(creada)}" + (pestanas > 1 ? $" ({pestanas} pestañas)" : "");
    public string PestanasCerrarTip => "Cerrar (Ctrl+W)";
    public string PestanasCerrarOtras => "Cerrar las demás";
    public string PestanasCerrarDerecha => "Cerrar las de la derecha";
    public string PestanasCerrarTodas => "Cerrar todas";
    public string PestanasReabrirCerrada => "Reabrir pestaña cerrada";
    public string PestanasMostrarExplorador => "Mostrar en el Explorador";
    public string PestanasEliminarHistorial => "Eliminar del historial…";
    public string PestanasEliminarTexto => "Se cierra la pestaña y se borra del historial con sus anotaciones. No se puede deshacer.";
    public string PestanasMinimizar => "Minimizar";
    public string PestanasMaximizar => "Maximizar";
    public string PestanasRestaurar => "Restaurar";

    // ---- Recientes
    public string RecientesTitulo => "Capturas recientes";
    public string RecientesOcultarTip => "Ocultar (Ctrl+H)";
    public string RecientesConservarTip => "Cuántas capturas se conservan; las más viejas se eliminan solas";
    public string RecientesEliminarTodas => "Eliminar todas";
    public string RecientesEliminarTodasTip => "Eliminar del historial todas las capturas que no estén abiertas";
    public string RecientesVacio => "Todavía no hay otras capturas en el historial.";
    public string RecientesEsta => "Esta captura";
    public string RecientesFecha(DateTime t, bool abierta) => $"{FechaDiaHora(t)}{(abierta ? " · abierta" : "")}";
    public string RecientesEsLaActual => "Es la captura que estás editando";
    public string RecientesAbrirEsta => "Abrir esta captura";
    public string RecientesEliminarTitulo(int n) => n == 1 ? "¿Eliminar 1 captura?" : $"¿Eliminar {n} capturas?";
    public string RecientesEliminarTexto => "Se borran del historial con sus anotaciones, y no se puede deshacer. Las que están abiertas se conservan.";
    public string RecientesFallaron(int n) => $"No se pudieron eliminar {n} capturas.";
    public string RecientesConservarUltimas(int n) => $"Conservar las últimas {n} ▾";
    public string RecientesConservarTodas => "Conservar todas ▾";
    public string RecientesOpcion(int n) => n > 0 ? $"Las últimas {n}" : "Todas (sin límite)";

    // ---- Editor
    public string EditorGuardado(DateTime t) => $"Guardado en historial {t:HH:mm:ss}";
    public string EditorErrorGuardar(string motivo) => "Error al guardar: " + motivo;
    public string EditorQuitarTitulo(int n) => n == 1 ? "¿Quitar la anotación?" : $"¿Quitar las {n} anotaciones?";
    public string EditorQuitarTexto => "Se borran todos los trazos y textos de esta captura. Se puede deshacer con Ctrl+Z.";
    public string EditorQuitar => "Quitar";
    public string EditorQuitado(int n) => n == 1 ? "Se quitó la anotación · Ctrl+Z la recupera" : $"Se quitaron {n} anotaciones · Ctrl+Z las recupera";
    public string EditorRecorteAyuda => "Arrastra los bordes o las esquinas · Enter aplica · Esc cancela";
    public string EditorSueltaAqui => "Suelta para abrir la imagen aquí";
    public string EditorSueltaPestana => "Suelta para abrir la imagen en otra pestaña";
    public string EditorNoSePudoAbrirImagen => "No se pudo abrir esa imagen.";
    public string EditorPx(double size) => $"{size} px";
    public string EditorZoom(double pct) => $"{pct}%";
    public string EditorNoPortapapeles => "No se pudo acceder al portapapeles. Intenta de nuevo.";
    public string EditorCopiadaConIdeas => "✓ Imagen e ideas copiadas (en Claude Code: Ctrl+V pega las ideas y Alt+V la imagen)";
    public string EditorCopiada => "✓ Imagen anotada copiada al portapapeles";
    public string EditorGuardadoEn(string ruta) => $"✓ Guardado en {ruta}";
    public string EditorFiltroGuardar => "Imagen PNG (*.png)|*.png|Imagen JPEG (*.jpg)|*.jpg";
    public string EditorNoSePudoGuardar => "No se pudo guardar";

    // ---- Ideas
    public string IdeasTitulo => "Idea";
    public string IdeasCerrarTip => "Cerrar (lo escrito queda guardado)";
    public string IdeasQuitarTip => "Quitar la idea (Ctrl+Z la devuelve)";
    public string IdeasArrastrarTip => "Arrastra para moverla";
    public string IdeasGuia => "Qué quieres decir con este número…";
    public string IdeasAtajos => "Enter guarda · Shift+Enter, otra línea · Esc cierra";
    public string IdeasCampoTip => "No sale en la imagen: se copia junto a ella";
    public string IdeasBotonTip => "Las ideas de esta captura: ir a una o copiar el texto";
    public string IdeasCopiarTexto => "Copiar texto";
    public string IdeasCopiarTextoTip => "Solo el texto de las ideas, con el encabezado de Ajustes";
    public string IdeasCopiadas => "✓ Ideas copiadas al portapapeles";
    public string IdeasFantasmaTip => "Clic para escribir su idea · sin idea no lleva número";
    public string IdeasNumeroTip => "Clic para escribir su idea · arrastra para mover el número · doble clic: volver a su lugar";

    // ---- Buzón
    public string BuzonTitulo(string app) => $"Enviar una sugerencia — {app}";
    public string BuzonIntro => "Se abre GitHub con la sugerencia ya escrita: revísala y toca «Submit new issue». Necesitas una cuenta de GitHub. Las sugerencias son públicas.";
    public string BuzonCopiarCaptura => "Copiar la última captura para pegarla en GitHub con Ctrl+V (se verá en público)";
    public string BuzonSinCapturas => "Todavía no hay capturas en el historial";
    public string BuzonTituloCampo => "Título";
    public string BuzonTextoCampo => "¿Qué te gustaría que cambie o que tenga Popete?";
    public string BuzonAbrirGitHub => "Abrir en GitHub";
    public string BuzonAbrirGitHubTip => "Abre el issue en el navegador para enviarlo (Ctrl+Enter)";
    public string BuzonNoSePudoCopiar => "No se pudo copiar la captura";
    public string BuzonNoSePudoCopiarTexto => "La sugerencia se abre igual; puedes adjuntar la imagen a mano en GitHub.";
    public string BuzonNoSePudoAbrirNavegador => "No se pudo abrir el navegador";
    public string BuzonSinInstalar => "sin instalar";
    public string BuzonLineaCaptura => "**Captura:** (pégala aquí con Ctrl+V)";
    public string BuzonCortado => "\n\n(El texto era muy largo para el enlace y se cortó: sigue escribiendo aquí.)";

    // ---- Fechas
    static readonly System.Globalization.CultureInfo Cult = new System.Globalization.CultureInfo("es");
    public string FechaLarga(DateTime t)
    {
        var s = t.ToString("dddd d 'de' MMMM, HH:mm", Cult);
        return s.Length == 0 ? s : char.ToUpper(s[0], Cult) + s[1..];
    }
    public string FechaCorta(DateTime t) => t.ToString("dd/MM/yyyy HH:mm");
    public string FechaHaceUnMomento => "Hace un momento";
    public string FechaHaceMin(int n) => $"Hace {n} min";
    public string FechaHoy(DateTime t) => $"Hoy {t:HH:mm}";
    public string FechaAyer(DateTime t) => $"Ayer {t:HH:mm}";
    public string FechaDiaSemana(DateTime t)
    {
        var s = t.ToString("dddd HH:mm", Cult);
        return s.Length == 0 ? s : char.ToUpper(s[0], Cult) + s[1..];
    }
    public string FechaDiaHora(DateTime t) => t.ToString("dd/MM HH:mm");
    public string FechaPestanaSemana(DateTime t)
    {
        var s = t.ToString("ddd", Cult).TrimEnd('.');
        return (s.Length == 0 ? s : char.ToUpper(s[0], Cult) + s[1..]) + t.ToString(" HH:mm");
    }

    // ---- Diálogo
    public string DialogoEntendido => "Entendido";

    // ---- Intro
    public string IntroBienvenida => "Te damos la bienvenida";
    public string IntroBienvenidaTexto => "Popete te ayuda a explicarle a la IA lo que ves: marcas la pantalla, escribes una idea en cada número y pegas todo en tu chat.";
    public string IntroIdiomaNota => "Elegido según tu Windows";
    public string IntroTemaNota => "Se cambia cuando quieras en Ajustes";
    public string IntroModoTitulo => "Elige cómo capturar";
    public string IntroModoTexto => "Lo puedes cambiar después en Ajustes › General.";
    public string IntroModoLugarDesc => "Marcas la captura justo donde estaba.";
    public string IntroModoPestanasDesc => "Cada captura se abre en el editor.";
    public string IntroInicioNota => "Popete te espera en la bandeja al encender la PC";
    public string IntroProbarTitulo => "Pruébalo ahora";
    public string IntroProbarTexto => "Te toma diez segundos.";
    public string IntroPaso1 => "Pulsa {0} y elige una zona";
    public string IntroPaso1Nota => "La captura se queda en su sitio, lista para marcar";
    public string IntroPaso2 => "Marca algo y escribe una idea";
    public string IntroPaso2Nota => "Cada idea recibe su número";
    public string IntroPaso3 => "Copia con {0} y pega en tu chat de IA";
    public string IntroPaso3Nota => "Van juntas la imagen y tus ideas";
    public string IntroOmitir => "Omitir";
    public string IntroAtras => "Atrás";
    public string IntroSiguiente => "Siguiente";
    public string IntroProbarAhora => "Probar ahora";
    public string IntroEscenaIdea1 => "¿Por qué me cobran este servicio?";
    public string IntroEscenaIdea2 => "¿Esto incluye el descuento?";
    public string IntroEscenaAtajo => "El mismo atajo de siempre.\nPopete se encarga del resto.";
}
