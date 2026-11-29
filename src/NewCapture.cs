// ----------------------------------------------------------------------------
//  Nueva captura: el único punto de entrada para capturar
//
//  Lo llaman el gancho (Win+Shift+S, Impr Pant), la bandeja, «Tomar captura» de
//  la pestaña nueva del editor y «Probar ahora» de la intro. Popete captura siempre él mismo
//  (ScreenSnip); el portapapeles queda para las capturas de otras herramientas
//  (un ajuste, apagado de fábrica).
//
//  Antes de la foto: la captura en el lugar que esté abierta se copia y se
//  cierra, y la ventana del editor se oculta (EditorShell.HideForCapture) para
//  que no salga en la imagen. Vuelve con el resultado (en pestañas, con la
//  pestaña nueva), al cerrarse la captura en el lugar (nunca junto a ella: le
//  quitaría el foco, que la cierra) o al cancelar, como estaba.
//
//  El resultado va según el modo de trabajo (en el lugar o en una pestaña),
//  salvo que se pida una pestaña: desde el editor, siempre en pestaña.
// ----------------------------------------------------------------------------
/// <summary>Adónde va la captura: según el modo, en una pestaña (desde el editor) o en la pestaña nueva desde la que se pidió.</summary>
enum CaptureTarget { ByMode, Tab, NewTab }

static class NewCapture
{
    [DllImport("dwmapi.dll")]
    static extern int DwmFlush();

    static CaptureTarget _target;
    static IntPtr _previous;            // la ventana que estaba al frente (nunca el editor oculto)
    static bool _editorWasForeground;   // el editor estaba al frente: al cancelar vuelve activo
    static bool _preparing;             // cerrando la captura en el lugar anterior: el editor no vuelve
    static CountdownWindow _countdown;

    /// <summary>Hay una cuenta regresiva o una selección en curso.</summary>
    public static bool Busy => ScreenSnip.Active || Counting;

    /// <summary>Corre la cuenta regresiva de una captura con retraso.</summary>
    public static bool Counting => _countdown != null;

    /// <summary>Empieza o termina la cuenta (CaptureHost le pasa Esc al gancho, también con los atajos en pausa).</summary>
    public static event Action<bool> CountingChanged;

    /// <summary>
    /// Empieza una captura: la selección de Popete, ya o después de <paramref name="delaySeconds"/>
    /// segundos de cuenta regresiva. Durante la cuenta, otro pedido (un atajo, que ya se tragó) la corta
    /// y empieza la selección ya; durante la selección, no hace nada.
    /// </summary>
    /// <param name="target">Desde el editor, <see cref="CaptureTarget.Tab"/>: el resultado se abre en una pestaña sea cual sea el modo.</param>
    public static void Start(int delaySeconds = 0, CaptureTarget target = CaptureTarget.ByMode)
    {
        // Con un diálogo modal de Popete abierto, no: la selección quedaría anidada en su bucle
        if (ScreenSnip.Active || ComponentDispatcher.IsThreadModal) return;
        if (Counting)
        {
            var countdown = _countdown;
            _countdown = null;
            countdown.Cancel();
            DwmFlush(); // como al terminar sola: que la tarjeta ya no esté en la pantalla al sacar la foto
            DwmFlush();
            SnipAfterCountdown();
            return;
        }
        _target = target;
        Prepare(); // al empezar la cuenta: el editor se va y se puede ir a abrir el menú que se quiere capturar
        if (delaySeconds <= 0)
        {
            Snip();
            return;
        }
        _countdown = new CountdownWindow(delaySeconds, () =>
        {
            _countdown = null; // ya se cerró sola
            SnipAfterCountdown();
        });
        CountingChanged?.Invoke(true);
        _countdown.Start();
    }

    /// <summary>
    /// Terminó la cuenta (sola o cortada por un atajo): la selección empieza con la ventana del frente de
    /// ahora (la del menú que se quería capturar). El aviso de fin de cuenta va después de empezar la
    /// selección, así el gancho (puesto solo para la cuenta, con los atajos en pausa) sigue para su Esc.
    /// </summary>
    static void SnipAfterCountdown()
    {
        _previous = ForegroundTarget.Current();
        Snip();
        CountingChanged?.Invoke(false);
    }

    /// <summary>Lo que tarda en irse un menú (con su fundido) o el desplegable de íconos ocultos de la bandeja.</summary>
    const int MenuFadeMs = 250;

    /// <summary>
    /// Desde un menú (la bandeja, el del «+») o el ícono de la bandeja: espera a que el menú se vaya de la
    /// pantalla, así no sale en la foto, y empieza la captura.
    /// </summary>
    public static void StartAfterMenu(int delaySeconds = 0, CaptureTarget target = CaptureTarget.ByMode)
    {
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(MenuFadeMs) };
        timer.Tick += (s, e) =>
        {
            timer.Stop();
            Start(delaySeconds, target);
        };
        timer.Start();
    }

    /// <summary>Esc desde el gancho (ni la selección ni la cuenta tienen el foco seguro): cancela lo que haya.</summary>
    public static void CancelFromKeyboard()
    {
        if (Counting)
        {
            var countdown = _countdown;
            _countdown = null;
            countdown.Cancel();
            CountingChanged?.Invoke(false);
            Cancelled();
        }
        else ScreenSnip.Cancel();
    }

    /// <summary>Copia y cierra la captura en el lugar, anota la ventana del frente y oculta el editor.</summary>
    static void Prepare()
    {
        if (InPlaceWindow.Current != null)
        {
            _preparing = true;
            try { InPlaceWindow.FinishCurrent(); }
            finally { _preparing = false; }
        }
        _previous = ForegroundTarget.Current(); // desde la bandeja, ni la barra de tareas ni la ventana oculta del ícono
        EditorShell.HideForCapture(out _editorWasForeground);
        if (_editorWasForeground) _previous = IntPtr.Zero;
        DwmFlush(); // que lo que se cerró u ocultó ya no esté en la pantalla al sacar la foto
    }

    static void Snip()
    {
        if (!ScreenSnip.Start(_previous, Done, Cancelled)) Cancelled();
    }

    /// <summary>Se soltó el recuadro: la captura va al historial y se abre en su lugar o en una pestaña.</summary>
    static void Done(BitmapSource img, MonitorInfo monitor, Int32Rect px)
    {
        try
        {
            // Siempre una sesión nueva, aunque la imagen sea igual a otra: reabrir la vieja traería sus
            // anotaciones (o dos editores sobre la misma carpeta, si está en una pestaña)
            var session = History.Create(img, ClipboardHelper.Signature(img));
            CaptureHost.PruneHistory();
            if (_target == CaptureTarget.NewTab)
                EditorShell.FillNewTab(session); // ocupa la pestaña nueva desde la que se pidió
            else if (_target == CaptureTarget.Tab || AppSettings.Current.ModoTrabajo == ModoTrabajo.Pestanas)
                CaptureHost.OpenEditor(session, autoClose: true); // vuelve la ventana, con la pestaña nueva
            else
                InPlaceWindow.Open(session, monitor, px, _previous, OnInPlaceClosed);
        }
        catch (Exception ex)
        {
            AppInfo.LogError(ex);
            EditorShell.RestoreAfterCapture(activate: _editorWasForeground);
        }
    }

    static void Cancelled() => EditorShell.RestoreAfterCapture(activate: _editorWasForeground);

    /// <summary>
    /// Se cerró la captura en el lugar. Con un clic afuera, el editor vuelve detrás, sin quitarle el foco
    /// al programa del clic; con Esc (o Ctrl+Enter), si el editor era lo que estaba al frente, vuelve activo.
    /// </summary>
    static void OnInPlaceClosed(bool backToPrevious)
    {
        if (!_preparing) EditorShell.RestoreAfterCapture(activate: backToPrevious && _editorWasForeground);
    }
}
