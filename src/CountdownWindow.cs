// ----------------------------------------------------------------------------
//  Cuenta regresiva de una captura con retraso (NewCapture)
//
//  Una tarjetita abajo a la derecha del área de trabajo del monitor del ratón,
//  con el número que baja (3, 2, 1) y «Esc para cancelar». Sirve para capturar
//  menús o tooltips que se cierran al tocar algo, así que nunca toma el foco
//  (WS_EX_NOACTIVATE): Esc llega por el gancho de teclado (SnipKeys.Counting).
//  Al llegar a cero se cierra y espera dos fotogramas de DWM antes de avisar:
//  no debe salir en la foto.
// ----------------------------------------------------------------------------
sealed class CountdownWindow : Window
{
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    static extern IntPtr GetWindowLongPtr(IntPtr hwnd, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    static extern IntPtr SetWindowLongPtr(IntPtr hwnd, int index, IntPtr value);

    [DllImport("user32.dll")]
    static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

    [DllImport("dwmapi.dll")]
    static extern int DwmFlush();

    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    const int GWL_EXSTYLE = -20;
    const long WS_EX_NOACTIVATE = 0x08000000, WS_EX_TOOLWINDOW = 0x80;
    const uint SWP_NOSIZE = 0x1, SWP_NOZORDER = 0x4, SWP_NOACTIVATE = 0x10;
    const int DWMWA_TRANSITIONS_FORCEDISABLED = 3;
    const double Gap = 24;      // DIP desde el borde del área de trabajo
    const double Shadow = 16;   // DIP alrededor de la tarjeta para la sombra

    readonly DispatcherTimer _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
    readonly TextBlock _number;
    readonly Action _finished;
    readonly MonitorInfo _monitor;
    int _left;
    bool _done;

    /// <param name="finished">A los <paramref name="seconds"/> segundos, ya cerrada y fuera de la pantalla.</param>
    public CountdownWindow(int seconds, Action finished)
    {
        _left = seconds;
        _finished = finished;
        var (cx, cy) = Monitors.Cursor();
        _monitor = Monitors.At(cx, cy);

        Title = AppInfo.Name;
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        Focusable = false;
        SizeToContent = SizeToContent.WidthAndHeight;
        Opacity = 0; // hasta quedar en su lugar
        FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI");
        UseLayoutRounding = true;

        _number = new TextBlock
        {
            Text = seconds.ToString(),
            FontSize = 40,
            FontWeight = FontWeights.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        _number.SetResourceReference(TextBlock.ForegroundProperty, "Texto");
        var hint = new TextBlock { Text = T.Actual.CuentaEscCancela, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center };
        hint.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        var stack = new StackPanel();
        stack.Children.Add(_number);
        stack.Children.Add(hint);

        var card = new Border
        {
            Child = stack,
            MinWidth = 132,
            Padding = new Thickness(20, 8, 20, 14),
            Margin = new Thickness(Shadow),
            CornerRadius = new CornerRadius(8),
            BorderThickness = new Thickness(1),
            Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 18, ShadowDepth = 3, Opacity = 0.25 },
        };
        card.SetResourceReference(Border.BackgroundProperty, "Superficie");
        card.SetResourceReference(Border.BorderBrushProperty, "Borde");
        Content = card;

        SourceInitialized += (s, e) =>
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            long ex = GetWindowLongPtr(hwnd, GWL_EXSTYLE).ToInt64();
            SetWindowLongPtr(hwnd, GWL_EXSTYLE, new IntPtr(ex | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW));
            int off = 1;
            DwmSetWindowAttribute(hwnd, DWMWA_TRANSITIONS_FORCEDISABLED, ref off, sizeof(int));
        };
        ContentRendered += (s, e) => Place();
        _timer.Tick += (s, e) => Tick();
    }

    /// <summary>La muestra y empieza a contar.</summary>
    public void Start()
    {
        Show();
        _timer.Start();
    }

    /// <summary>Esc: se cierra sin avisar.</summary>
    public void Cancel()
    {
        _done = true;
        _timer.Stop();
        Close();
    }

    void Tick()
    {
        if (_done) return;
        _left--;
        if (_left > 0)
        {
            _number.Text = _left.ToString();
            return;
        }
        _done = true;
        _timer.Stop();
        Close();
        DwmFlush(); // dos fotogramas: que ya no esté en la pantalla cuando se saque la foto
        DwmFlush();
        _finished();
    }

    /// <summary>Abajo a la derecha del área de trabajo del monitor del ratón, en píxeles.</summary>
    void Place()
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        double scale = VisualTreeHelper.GetDpi(this).DpiScaleX;
        var work = _monitor.Work;
        int w = (int)Math.Ceiling(ActualWidth * scale), h = (int)Math.Ceiling(ActualHeight * scale);
        int inset = (int)Math.Round((Gap - Shadow) * scale);
        SetWindowPos(hwnd, IntPtr.Zero, work.X + work.Width - w - inset, work.Y + work.Height - h - inset, 0, 0,
            SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);
        Opacity = 1;
    }
}
