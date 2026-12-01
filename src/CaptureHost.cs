// ----------------------------------------------------------------------------
//  Ícono en la bandeja, atajos (Win+Shift+S e Impr Pant con el gancho, el del
//  historial rápido con RegisterHotKey) y, si se pidió en Ajustes, escucha del
//  portapapeles para las capturas de otras herramientas.
// ----------------------------------------------------------------------------
sealed class CaptureHost : IDisposable
{
    const int WM_CLIPBOARDUPDATE = 0x031D;
    static readonly IntPtr HWND_MESSAGE = new IntPtr(-3);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool AddClipboardFormatListener(IntPtr hwnd);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

    const int WM_HOTKEY = 0x0312;
    const int QuickHistoryHotkeyId = 1;
    const uint MOD_NOREPEAT = 0x4000; // mantener la tecla no repite: cada toque baja una

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint vk);

    [DllImport("user32.dll")]
    static extern bool UnregisterHotKey(IntPtr hwnd, int id);

    // Con los dos lados por debajo (en píxeles de la captura), la captura no abre el editor: un clic
    // o un arrastre corto sin querer en Win+Shift+S, o un ícono suelto (nota 50).
    const int MinCaptureSide = 50;

    static CaptureHost _current;

    readonly Application _app;
    readonly DispatcherTimer _debounce;
    readonly List<System.Drawing.Image> _menuThumbs = new List<System.Drawing.Image>();
    HwndSource _source;
    System.Windows.Forms.NotifyIcon _tray;
    /// <summary>Los retrasos de «Nueva captura con retraso» (bandeja y el «+» del editor), en segundos.</summary>
    public static readonly int[] CaptureDelays = { 3, 5, 10 };

    System.Windows.Forms.ToolStripItem _newItem, _openItem;
    System.Windows.Forms.ToolStripMenuItem _delayItem;
    System.Windows.Forms.ToolStripMenuItem _resumeItem;
    System.Windows.Forms.ToolStripMenuItem _pauseItem;
    System.Windows.Forms.ToolStripMenuItem _startupItem;
    System.Windows.Forms.ToolStripItem _historyItem, _clipboardItem, _settingsItem, _suggestionItem, _quitItem;
    HistoryWindow _historyWindow;
    UpdateChecker _updates;
    bool _paused;
    bool _listening;       // AddClipboardFormatListener puesto (ajuste CapturasDeOtras)
    Hotkey _hotkey;       // el atajo del historial rápido registrado ahora (null = ninguno)
    bool _hotkeyPaused;    // Ajustes está grabando una combinación nueva
    KeyboardHook _snipHook; // Win+Shift+S e Impr Pant para Popete (salvo con «Pausar atajos»)

    public CaptureHost(Application app)
    {
        _app = app;
        // El portapapeles suele cambiar varias veces seguidas por captura: se agrupan.
        _debounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(350) };
        _debounce.Tick += (s, e) => { _debounce.Stop(); TryOpenFromClipboard(); };
    }

    public void Start()
    {
        PruneHistory();
        History.LoadKnownSignatures();

        // Ventana "message-only" invisible que recibe WM_CLIPBOARDUPDATE
        var p = new HwndSourceParameters("PopeteListener")
        {
            ParentWindow = HWND_MESSAGE,
            WindowStyle = 0,
            Width = 0,
            Height = 0,
        };
        _source = new HwndSource(p);
        _source.AddHook(WndProc);
        UpdateClipboardListener();
        AppSettings.Changed += UpdateClipboardListener;
        CreateTray();

        _current = this;
        RegisterQuickHistoryHotkey();
        AppSettings.Changed += RegisterQuickHistoryHotkey;
        ScreenSnip.SelectingChanged += OnSnipSelecting;
        NewCapture.CountingChanged += OnCountingChanged;
        UpdateSnipHook();
        AppSettings.Changed += UpdateSnipHook;
        if (SnipHookFailed)
            _tray.ShowBalloonTip(4000, AppInfo.Name,
                T.Actual.BandejaSnipFallo,
                System.Windows.Forms.ToolTipIcon.Warning);
        if (HotkeyFailed)
            _tray.ShowBalloonTip(4000, AppInfo.Name,
                T.Actual.BandejaAtajoOcupado(AppSettings.Current.AtajoHistorial.Text),
                System.Windows.Forms.ToolTipIcon.Warning);
    }

    IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_CLIPBOARDUPDATE && !_paused)
        {
            _debounce.Stop();
            _debounce.Start();
        }
        // El historial rápido funciona también con la detección en pausa
        else if (msg == WM_HOTKEY && wParam.ToInt32() == QuickHistoryHotkeyId && _hotkey != null)
        {
            QuickHistoryWindow.OnHotkey(_hotkey);
            handled = true;
        }
        return IntPtr.Zero;
    }

    // ------------------------------------------------------------------ atajo del historial rápido
    /// <summary>El atajo de Ajustes no se pudo registrar: otro programa ya usa esa combinación.</summary>
    public static bool HotkeyFailed { get; private set; }

    /// <summary>Mientras Ajustes graba una combinación, el atajo actual no debe abrir el historial rápido.</summary>
    public static void PauseHotkey(bool paused)
    {
        if (_current == null) return;
        _current._hotkeyPaused = paused;
        _current.RegisterQuickHistoryHotkey();
    }

    /// <summary>Registra el atajo de los ajustes (corre también en cada AppSettings.Changed).</summary>
    void RegisterQuickHistoryHotkey()
    {
        var wanted = _hotkeyPaused ? null : AppSettings.Current.AtajoHistorial;
        if (wanted != null && !wanted.IsValid) wanted = null; // ajustes.json editado a mano
        if (wanted == _hotkey && !HotkeyFailed) return; // record: compara modificadores y tecla

        if (_hotkey != null) UnregisterHotKey(_source.Handle, QuickHistoryHotkeyId);
        _hotkey = null;
        HotkeyFailed = false;
        if (wanted == null) return;
        if (RegisterHotKey(_source.Handle, QuickHistoryHotkeyId, (uint)wanted.Modificadores | MOD_NOREPEAT,
                (uint)KeyInterop.VirtualKeyFromKey(wanted.Tecla)))
            _hotkey = wanted;
        else
            HotkeyFailed = true;
    }

    // ------------------------------------------------------------------ Win+Shift+S e Impr Pant
    /// <summary>Windows no dejó instalar el hook: Win+Shift+S e Impr Pant siguen siendo de Windows.</summary>
    public static bool SnipHookFailed { get; private set; }

    /// <summary>
    /// Instala o quita el hook de Win+Shift+S e Impr Pant según la pausa (corre también en cada
    /// AppSettings.Changed), en los dos modos de trabajo. Con «Pausar atajos» no queda ninguno, salvo
    /// mientras corre una cuenta regresiva y su selección: entonces solo atrapa Esc (los atajos siguen siendo de Windows).
    /// </summary>
    void UpdateSnipHook()
    {
        bool wanted = !_paused || NewCapture.Busy;
        if (wanted != (_snipHook != null))
        {
            if (wanted)
            {
                var hook = new KeyboardHook(() => NewCapture.Start(), NewCapture.CancelFromKeyboard);
                SnipHookFailed = !hook.Installed;
                if (hook.Installed) _snipHook = hook;
                else hook.Dispose();
            }
            else
            {
                _snipHook.Dispose();
                _snipHook = null;
                SnipHookFailed = false;
            }
        }
        if (_snipHook != null)
        {
            _snipHook.Shortcuts = !_paused;
            _snipHook.Counting = NewCapture.Counting;
            _snipHook.Selecting = ScreenSnip.Active;
        }
    }

    void OnSnipSelecting(bool selecting)
    {
        UpdateSnipHook(); // en pausa, el gancho de la cuenta sigue durante su selección y se va al terminar
    }

    /// <summary>Empieza o termina una cuenta regresiva: el gancho atrapa Esc (en pausa, se pone solo para eso).</summary>
    void OnCountingChanged(bool counting) => UpdateSnipHook();

    // ------------------------------------------------------------------ capturas de otras herramientas
    /// <summary>
    /// Escucha el portapapeles solo con «Abrir también las capturas de otras herramientas» encendido
    /// (corre también en cada AppSettings.Changed). Apagado, copiar una imagen no abre nada.
    /// </summary>
    void UpdateClipboardListener()
    {
        bool wanted = AppSettings.Current.CapturasDeOtras;
        if (wanted == _listening) return;
        _listening = wanted ? AddClipboardFormatListener(_source.Handle) : !RemoveClipboardFormatListener(_source.Handle);
        if (!_listening) _debounce.Stop();
    }

    void TryOpenFromClipboard()
    {
        // Las imágenes copiadas de Excel, el navegador, etc. no son capturas: no abren el editor
        // (sí desde la bandeja, con "Abrir imagen del portapapeles").
        var img = ClipboardHelper.TryGetImage(onlyScreenshots: true);
        if (img == null) return;

        // Las muy pequeñas tampoco, ni pasan al historial (sí desde la bandeja).
        if (img.PixelWidth < MinCaptureSide && img.PixelHeight < MinCaptureSide) return;

        // Solo se abren imágenes nunca vistas. Algunos programas (Escritorio
        // remoto, historial del portapapeles, gestores de portapapeles...)
        // vuelven a publicar la misma imagen; esas se ignoran siempre.
        var sig = ClipboardHelper.Signature(img);
        if (History.IsKnown(sig)) return;

        OpenEditor(History.Create(img, sig), autoClose: true);
        PruneHistory();
    }

    // ------------------------------------------------------------------ arrastrar imágenes
    public static readonly string[] ImageExtensions = { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff", ".webp", ".ico" };

    /// <summary>¿Lo que se arrastra trae alguna imagen? (archivos de imagen o una imagen en sí)</summary>
    public static bool HasImages(IDataObject data) =>
        data.GetDataPresent(DataFormats.FileDrop)
            ? ((string[])data.GetData(DataFormats.FileDrop)).Any(f => ImageExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            : data.GetDataPresent("PNG") || data.GetDataPresent(DataFormats.Bitmap);

    /// <summary>Las imágenes de lo que se soltó: archivos (Explorador) o una imagen (navegador, otras apps).</summary>
    public static List<BitmapSource> ImagesFrom(IDataObject data)
    {
        var images = new List<BitmapSource>();
        if (data.GetDataPresent(DataFormats.FileDrop))
        {
            foreach (var f in (string[])data.GetData(DataFormats.FileDrop))
            {
                if (!ImageExtensions.Contains(Path.GetExtension(f).ToLowerInvariant())) continue;
                try { images.Add(History.LoadImage(f)); } catch { /* formato que Windows no sabe abrir */ }
            }
        }
        else if (data.GetData("PNG") is MemoryStream png && ClipboardHelper.TryDecode(png) is BitmapSource fromPng)
        {
            images.Add(fromPng);
        }
        else if (data.GetData(DataFormats.Bitmap) is BitmapSource bmp)
        {
            images.Add(bmp); // también si el "PNG" no se pudo leer
        }
        return images;
    }

    /// <summary>
    /// Abre en el editor las imágenes soltadas sobre <paramref name="target"/> (o sobre la ventana de
    /// historial, sin editor): EditorShell.OpenImages decide si ocupan la pestaña o van al lado. Una imagen
    /// que ya está en el historial abre esa captura en vez de duplicarla.
    /// </summary>
    public static int OpenDropped(IDataObject data, EditorView target) => EditorShell.OpenImages(ImagesFrom(data), target);

    /// <summary>
    /// Aplica el límite de capturas del historial, sin tocar las que están en pestañas (abiertas, o
    /// guardadas para cuando se vuelva a abrir la ventana).
    /// </summary>
    public static void PruneHistory() =>
        History.Prune(AppSettings.Current.MaxCapturas, s => EditorShell.Keeps(s.Meta.Id));

    /// <summary>Abre la captura en una pestaña de la ventana del editor (o elige la que ya la tiene).</summary>
    /// <param name="autoClose">Captura nueva (de Popete o del portapapeles): se cierra sola si se deja sin tocar.</param>
    public static void OpenEditor(Session s, bool autoClose = false) => EditorShell.Open(s, autoClose);

    /// <summary>Globo en la bandeja: para avisos de ventanas que ya se cerraron (el historial rápido).</summary>
    public static void Notify(string text) =>
        _current?._tray.ShowBalloonTip(3000, AppInfo.Name, text, System.Windows.Forms.ToolTipIcon.Warning);

    void OpenFromClipboardManually()
    {
        var img = ClipboardHelper.TryGetImage();
        if (img == null)
        {
            _tray.ShowBalloonTip(2000, AppInfo.Name, T.Actual.BandejaSinImagen,
                System.Windows.Forms.ToolTipIcon.Info);
            return;
        }
        var sig = ClipboardHelper.Signature(img);
        OpenEditor(History.FindBySignature(sig) ?? History.Create(img, sig));
        PruneHistory();
    }

    void ShowHistory()
    {
        if (_historyWindow == null)
        {
            _historyWindow = new HistoryWindow(s => OpenEditor(s));
            _historyWindow.Closed += (s, e) => _historyWindow = null;
            _historyWindow.Show();
        }
        if (_historyWindow.WindowState == WindowState.Minimized) _historyWindow.WindowState = WindowState.Normal;
        _historyWindow.Activate();
    }

    void CreateTray()
    {
        var menu = new System.Windows.Forms.ContextMenuStrip();

        // Arriba, en negrita, la acción del clic en el ícono (abrir Popete); después, capturar
        _openItem = menu.Items.Add("", null, (s, e) => OpenPopete());
        _newItem = menu.Items.Add("", null, (s, e) => NewCapture.StartAfterMenu());
        _delayItem = new System.Windows.Forms.ToolStripMenuItem();
        foreach (int seconds in CaptureDelays)
        {
            int n = seconds;
            _delayItem.DropDownItems.Add("", null, (s, e) => NewCapture.StartAfterMenu(n));
        }
        menu.Items.Add(_delayItem);
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());

        _resumeItem = new System.Windows.Forms.ToolStripMenuItem();
        _resumeItem.DropDownItems.Add(T.Actual.BandejaCargando); // para que muestre la flecha del submenú
        _resumeItem.DropDownOpening += (s, e) => BuildResumeMenu();
        menu.Items.Add(_resumeItem);
        _historyItem = menu.Items.Add("", null, (s, e) => ShowHistory());
        _clipboardItem = menu.Items.Add("", null, (s, e) => OpenFromClipboardManually());
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());

        _pauseItem = new System.Windows.Forms.ToolStripMenuItem(null, null, (s, e) => TogglePause());
        _startupItem = new System.Windows.Forms.ToolStripMenuItem(null, null, (s, e) => ToggleStartup())
        {
            Checked = StartupHelper.IsEnabled(),
        };
        menu.Items.Add(_pauseItem);
        menu.Items.Add(_startupItem);
        _settingsItem = menu.Items.Add("", null, (s, e) => SettingsWindow.Show(null));
        _suggestionItem = menu.Items.Add("", null, (s, e) => SuggestionWindow.Show(null));
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
        // "Iniciar con Windows" también se cambia desde Ajustes: se relee al abrir el menú
        menu.Opening += (s, e) => _startupItem.Checked = StartupHelper.IsEnabled();
        _quitItem = menu.Items.Add("", null, (s, e) => _app.Shutdown());

        // Colores del tema también en el menú de la bandeja (es de WinForms: va aparte)
        menu.Font = new System.Drawing.Font("Segoe UI", 9.5f);
        _openItem.Font = new System.Drawing.Font(menu.Font, System.Drawing.FontStyle.Bold);
        menu.Padding = new System.Windows.Forms.Padding(2, 4, 2, 4);
        ApplyTrayTheme(menu);
        Theme.Changed += () => ApplyTrayTheme(menu);

        _tray = new System.Windows.Forms.NotifyIcon
        {
            Icon = AppInfo.TrayIcon(),
            ContextMenuStrip = menu,
            Visible = true,
        };
        ApplyTrayTexts();
        T.Changed += ApplyTrayTexts; // el menú no se recrea (UpdateChecker guarda una referencia): se le cambia el texto
        // Un clic izquierdo abre Popete (el editor como quedó); capturar está en el menú del clic
        // derecho y en los atajos. Sin doble clic: antes llegaría un clic simple.
        _tray.MouseClick += (s, e) =>
        {
            if (e.Button != System.Windows.Forms.MouseButtons.Left) return;
            // Durante la cuenta regresiva o la selección el editor está oculto a propósito: traerlo lo sacaría en la foto
            if (NewCapture.Busy) return;
            OpenPopete();
            // Con el ícono entre los ocultos, si el editor no llegó al frente el desplegable sigue
            // abierto. Se mira un rato después (cuando ya se activó lo que se abrió) y se cierra con
            // Esc solo si el desplegable sigue siendo lo que está al frente.
            var later = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
            later.Tick += (s2, e2) => { later.Stop(); ForegroundTarget.CloseTrayOverflow(); };
            later.Start();
        };
        // La intro del primer uso (instalación nueva, o una vez al pasar a la 1.5.0) reemplaza a los
        // globos de «Activo» y de las novedades: para quien ya usaba Popete, las de esta versión
        // quedan vistas. Sale cuando la bandeja ya está.
        var settings = AppSettings.Current;
        var intro = Intro.Decidir(settings.IntroVista, AppInfo.PackageVersion, settings.UltimaVersionVista);
        if (intro.Mostrar)
        {
            if (settings.UltimaVersionVista != intro.UltimaVersionVista)
            {
                settings.UltimaVersionVista = intro.UltimaVersionVista;
                try { settings.Save(); } catch { /* se reintenta al cerrar la intro, que también guarda */ }
            }
            Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => IntroWindow.Show(null)));
        }
        // Después de actualizar, el globo de las novedades reemplaza al de «Activo»
        else if (!WhatsNewWindow.OfferAfterUpdate(_tray))
            _tray.ShowBalloonTip(2500, AppInfo.FullName,
                T.Actual.BandejaActivo, System.Windows.Forms.ToolTipIcon.Info);

        _updates = new UpdateChecker(_tray, menu); // aviso de versión nueva (solo desde la Store)
    }

    /// <summary>
    /// «Abrir Popete»: la ventana del editor como quedó (con la pestaña elegida); si no había pestañas,
    /// la captura más reciente, y si no hay ninguna, el historial.
    /// </summary>
    void OpenPopete()
    {
        if (EditorShell.Reopen()) return;
        var last = History.List().FirstOrDefault();
        if (last != null) OpenEditor(last);
        else ShowHistory();
    }

    /// <summary>Pone los textos del menú y del ícono en el idioma actual, respetando la pausa.</summary>
    void ApplyTrayTexts()
    {
        var t = T.Actual;
        _newItem.Text = t.BandejaNuevaCaptura;
        _delayItem.Text = t.BandejaConRetraso;
        for (int i = 0; i < CaptureDelays.Length; i++) _delayItem.DropDownItems[i].Text = t.RetrasoSegundos(CaptureDelays[i]);
        _openItem.Text = t.BandejaAbrirApp(AppInfo.Name);
        _resumeItem.Text = t.BandejaRetomar;
        _historyItem.Text = t.BandejaHistorial;
        _clipboardItem.Text = t.BandejaAbrirPortapapeles;
        _pauseItem.Text = _paused ? t.BandejaReanudar : t.BandejaPausar;
        _startupItem.Text = t.BandejaIniciarConWindows;
        _settingsItem.Text = t.BandejaAjustes;
        _suggestionItem.Text = t.BandejaSugerencia;
        _quitItem.Text = t.BandejaSalir;
        _tray.Text = _paused ? AppInfo.Name + t.BandejaEnPausa : AppInfo.FullName;
    }

    void ApplyTrayTheme(System.Windows.Forms.ContextMenuStrip menu)
    {
        var colors = new TrayColors(Theme.IsDark);
        menu.Renderer = new System.Windows.Forms.ToolStripProfessionalRenderer(colors) { RoundedEdges = true };
        menu.BackColor = colors.Back;
        menu.ForeColor = colors.Fore;
        foreach (var sub in new[] { _resumeItem, _delayItem })
        {
            sub.DropDown.BackColor = colors.Back;
            sub.DropDown.ForeColor = colors.Fore;
        }
    }

    /// <summary>Paleta del menú de la bandeja: la misma del tema claro/oscuro de las ventanas.</summary>
    sealed class TrayColors : System.Windows.Forms.ProfessionalColorTable
    {
        public readonly System.Drawing.Color Back, Fore, Hover, Border, Line;

        public TrayColors(bool dark)
        {
            UseSystemColors = false;
            Back = dark ? System.Drawing.Color.FromArgb(0x32, 0x33, 0x38) : System.Drawing.Color.White;
            Fore = dark ? System.Drawing.Color.FromArgb(0xF3, 0xF3, 0xF3) : System.Drawing.Color.FromArgb(0x1B, 0x1B, 0x1F);
            Hover = dark ? System.Drawing.Color.FromArgb(0x44, 0x46, 0x4D) : System.Drawing.Color.FromArgb(0xEB, 0xED, 0xF0);
            Border = dark ? System.Drawing.Color.FromArgb(0x50, 0x52, 0x59) : System.Drawing.Color.FromArgb(0xD1, 0xD4, 0xDA);
            Line = dark ? System.Drawing.Color.FromArgb(0x3D, 0x3E, 0x44) : System.Drawing.Color.FromArgb(0xE1, 0xE3, 0xE8);
        }

        public override System.Drawing.Color ToolStripDropDownBackground => Back;
        public override System.Drawing.Color ImageMarginGradientBegin => Back;
        public override System.Drawing.Color ImageMarginGradientMiddle => Back;
        public override System.Drawing.Color ImageMarginGradientEnd => Back;
        public override System.Drawing.Color MenuBorder => Border;
        public override System.Drawing.Color MenuItemBorder => Hover;
        public override System.Drawing.Color MenuItemSelected => Hover;
        public override System.Drawing.Color MenuItemSelectedGradientBegin => Hover;
        public override System.Drawing.Color MenuItemSelectedGradientEnd => Hover;
        public override System.Drawing.Color MenuItemPressedGradientBegin => Hover;
        public override System.Drawing.Color MenuItemPressedGradientEnd => Hover;
        public override System.Drawing.Color CheckBackground => Hover;
        public override System.Drawing.Color CheckSelectedBackground => Hover;
        public override System.Drawing.Color CheckPressedBackground => Hover;
        public override System.Drawing.Color SeparatorDark => Line;
        public override System.Drawing.Color SeparatorLight => Back;
    }

    void BuildResumeMenu()
    {
        foreach (var img in _menuThumbs) img.Dispose();
        _menuThumbs.Clear();
        _resumeItem.DropDownItems.Clear();

        var sessions = History.List().Take(12).ToList();
        if (sessions.Count == 0)
        {
            _resumeItem.DropDownItems.Add(new System.Windows.Forms.ToolStripMenuItem(T.Actual.BandejaSinCapturas) { Enabled = false });
            return;
        }

        foreach (var s in sessions)
        {
            var session = s;
            bool abierta = EditorShell.IsOpen(s.Meta.Id);
            var item = new System.Windows.Forms.ToolStripMenuItem(
                T.Actual.BandejaFilaCaptura(s.Meta.Updated, s.Meta.Width, s.Meta.Height, abierta),
                LoadMenuThumb(s.ThumbPath),
                (o, e) => OpenEditor(session))
            {
                ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None,
            };
            _resumeItem.DropDownItems.Add(item);
        }
        _resumeItem.DropDownItems.Add(new System.Windows.Forms.ToolStripSeparator());
        _resumeItem.DropDownItems.Add(T.Actual.BandejaVerHistorialCompleto, null, (o, e) => ShowHistory());
    }

    System.Drawing.Image LoadMenuThumb(string path)
    {
        try
        {
            if (!File.Exists(path)) return null;
            using var ms = new MemoryStream(File.ReadAllBytes(path));
            using var full = System.Drawing.Image.FromStream(ms);
            int h = 40;
            int w = Math.Max(1, full.Width * h / full.Height);
            if (w > 80) { w = 80; h = Math.Max(1, full.Height * w / full.Width); }
            var thumb = new System.Drawing.Bitmap(full, new System.Drawing.Size(w, h));
            _menuThumbs.Add(thumb);
            return thumb;
        }
        catch
        {
            return null;
        }
    }

    void TogglePause()
    {
        _paused = !_paused;
        ApplyTrayTexts();
        UpdateSnipHook(); // en pausa, Win+Shift+S e Impr Pant vuelven a ser de Windows
    }

    void ToggleStartup()
    {
        bool on = !StartupHelper.IsEnabled();
        bool now = StartupHelper.Set(on);
        _startupItem.Checked = now;
        if (on && !now) ConfirmDialog.Inform(null, T.Actual.BandejaIniciarConWindows, T.Actual.AjustesInicioBloqueado);
    }

    public void Dispose()
    {
        T.Changed -= ApplyTrayTexts;
        if (_source != null)
        {
            AppSettings.Changed -= RegisterQuickHistoryHotkey;
            AppSettings.Changed -= UpdateSnipHook;
            ScreenSnip.SelectingChanged -= OnSnipSelecting;
            NewCapture.CountingChanged -= OnCountingChanged;
            _snipHook?.Dispose();
            _snipHook = null;
            if (_hotkey != null) UnregisterHotKey(_source.Handle, QuickHistoryHotkeyId);
            _hotkey = null;
            AppSettings.Changed -= UpdateClipboardListener;
            if (_listening) RemoveClipboardFormatListener(_source.Handle);
            _listening = false;
            _source.Dispose();
            _source = null;
        }
        if (_tray != null)
        {
            _tray.Visible = false;
            _tray.Dispose();
            _tray = null;
        }
        foreach (var img in _menuThumbs) img.Dispose();
        _menuThumbs.Clear();
    }
}
