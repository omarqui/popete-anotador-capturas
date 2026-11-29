// ----------------------------------------------------------------------------
//  Ventana del editor: una sola, con una pestaña por captura
//
//  Las pestañas van en la barra de título (EditorShell.TitleBar.cs y
//  EditorShell.Tabs.cs). Cada pestaña tiene su EditorView, que se crea recién
//  cuando se la elige por primera vez (las restauradas no cargan nada hasta
//  entonces) y después queda vivo, oculto, hasta que se cierra la pestaña.
//
//  Restaurar: las pestañas abiertas y su orden se guardan en ventana.json en
//  cada cambio (ShellState). Al cerrar con la X quedan guardadas y vuelven la
//  próxima vez que se abre la ventana; "Cerrar todas" las vacía.
//
//  Salida rápida (copiar y cerrar, cierre automático, y Ctrl+W o la × en una
//  captura nueva sin tocar): cierra la pestaña y, si las que quedan son solo
//  restauradas que nadie tocó, también la ventana (Dismiss). Así, una captura
//  nueva que abrió la ventana se copia (o se descarta) y se vuelve al programa
//  de antes, como cuando cada captura era su propia ventana. Esc nunca cierra
//  una pestaña (issue #2).
//
//  Las pestañas cerradas a mano o con la salida rápida van a una pila de la
//  sesión (ClosedTabs): Ctrl+Shift+T las reabre, de la última a la primera. No
//  entran las de la ventana entera cerrada (ya vuelven por ShellState), las
//  reemplazadas al soltar una imagen ni las eliminadas del historial.
// ----------------------------------------------------------------------------
sealed partial class EditorShell : Window, IEditorHost
{
    /// <summary>
    /// Una pestaña: su captura, su cabecera y, desde que se eligió por primera vez, su editor. La pestaña
    /// nueva (el «+», Ctrl+N) no tiene captura: tiene el lienzo para abrir, capturar, pegar o soltar.
    /// </summary>
    sealed class Tab
    {
        public Session Session;     // null en la pestaña nueva
        public EditorView View;     // null hasta que se elige: las restauradas no cargan nada antes
        public NewTabView NewView;  // el lienzo de la pestaña nueva, desde que se elige
        public bool IsNew => Session == null;
        public FrameworkElement Element => (FrameworkElement)View ?? NewView;
        public Border Header;
        public Image Thumb;
        public TextBlock Text;
        public Button CloseButton;
        public bool Engaged;        // se abrió en esta ventana o se eligió a mano (no es solo restaurada)
        public bool AutoClose;      // captura nueva (de Popete o del portapapeles): se cierra sola si no se toca
        public Tab ReturnTo;        // la que estaba elegida cuando se abrió esta: al cerrarla se vuelve ahí
    }

    static EditorShell _current;

    /// <summary>Las pestañas cerradas en la sesión (Ctrl+Shift+T). Estática: sobrevive a la ventana.</summary>
    static readonly ClosedTabs Reopenable = new ClosedTabs();

    readonly List<Tab> _tabs = new List<Tab>();
    readonly Grid _content = new Grid();     // los editores creados; solo el elegido está visible
    readonly DockPanel _root = new DockPanel();
    Tab _selected;
    Tab _restoredActive;                      // la que estaba elegida cuando se cerró la ventana la vez anterior
    bool _closing;
    bool _clearOnClose;                       // "Cerrar todas": no queda nada para la próxima vez
    bool _hiddenForCapture;                   // oculta mientras se captura (NewCapture): vuelve con el resultado o al cancelar
    WindowState _restoreState = WindowState.Normal; // a qué vuelve si está minimizada

    // ------------------------------------------------------------------ desde afuera
    /// <summary>
    /// Abre <paramref name="s"/> en una pestaña (o elige la que ya la tiene) y trae la ventana al
    /// frente. Si la ventana estaba cerrada, se abre con las pestañas de la vez anterior.
    /// </summary>
    /// <param name="autoClose">Captura nueva (de Popete o del portapapeles): se cierra sola si se deja sin tocar.</param>
    public static void Open(Session s, bool autoClose = false)
    {
        if (!File.Exists(s.OriginalPath))
        {
            ConfirmDialog.Inform(_current, T.Actual.PestanasNoSePudoAbrir, T.Actual.PestanasYaNoEsta);
            return;
        }
        bool created = _current == null;
        var shell = created ? Create(s) : _current;
        var tab = shell.Find(s.Meta.Id);
        if (tab == null)
        {
            tab = shell.AddTab(s, shell._tabs.Count);
            tab.AutoClose = autoClose;
        }
        tab.Engaged = true;
        // Al cerrarla se vuelve a la que se estaba mirando (con la ventana recién abierta, la de la vez anterior)
        var before = shell._selected ?? shell._restoredActive;
        if (tab != shell._selected) tab.ReturnTo = before != tab ? before : null;
        if (!shell.Select(tab, byUser: false))
        {
            // No llegó a mostrarse: sin esa pestaña no se abre (las restauradas siguen guardadas)
            if (created)
            {
                _current = null;
                shell.Close();
            }
            return;
        }
        if (created) shell.Show();
        shell.BringToFront();
        WhatsNewWindow.OnEditorShown(shell); // la primera vez después de actualizar
        shell.SaveState();
    }

    /// <summary>
    /// Clic en la bandeja: trae la ventana o la vuelve a abrir como quedó, con la pestaña que
    /// estaba elegida. Devuelve false si está cerrada y no hay pestañas guardadas.
    /// </summary>
    public static bool Reopen()
    {
        if (_current != null)
        {
            _current.BringToFront();
            return true;
        }
        var saved = SavedSessions();
        if (saved.Count == 0) return false;
        // Si la elegida ya no está (se cerró con la ventana), la que se tocó por última vez
        Open(saved.FirstOrDefault(s => s.Meta.Id == ShellState.Current.Activa)
             ?? saved.OrderByDescending(s => s.Meta.Updated).First());
        return true;
    }

    /// <summary>
    /// La captura en el lugar pasa a una pestaña con su mismo editor, tal como está (deshacer,
    /// selección e idea abierta incluidos). Abre la ventana si estaba cerrada.
    /// </summary>
    public static void Adopt(EditorView view)
    {
        bool created = _current == null;
        var shell = created ? Create(view.Session) : _current;
        var tab = shell.Find(view.Session.Meta.Id);
        if (tab?.View != null)
        {
            // Otro editor de la misma captura (raro): gana este. Sin CloseTab, que con la última cierra la ventana
            tab.View.PrepareClose();
            if (shell._selected == tab) shell._selected = null;
            shell.RemoveTab(tab);
            tab.View.NotifyClosed();
            tab = null;
        }
        tab ??= shell.AddTab(view.Session, shell._tabs.Count);
        tab.Engaged = true;
        var before = shell._selected ?? shell._restoredActive;
        tab.ReturnTo = before != tab ? before : null;
        view.MoveTo(shell);
        tab.View = view;
        shell.Mount(tab);
        shell.Select(tab, byUser: false, keepStyle: true);
        if (created) shell.Show();
        shell.BringToFront();
        shell.SaveState();
    }

    // IEditorHost: una pestaña
    Window IEditorHost.Window => this;
    bool IEditorHost.InPlace => false;
    void IEditorHost.OpenInTab(EditorView view) { } // ya está en una

    public static bool IsOpen(string id) => _current?.Find(id) != null;

    /// <summary>Para el límite del historial: abiertas, o guardadas para cuando se vuelva a abrir la ventana.</summary>
    public static bool Keeps(string id) =>
        _current != null ? _current.Find(id) != null : ShellState.Current.Pestanas.Contains(id);

    /// <summary>Cierra la ventana como con la X: las pestañas quedan para la próxima vez.</summary>
    public static void CloseWindow() => _current?.Close();

    // ------------------------------------------------------------------ oculta durante una captura
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    const int DWMWA_TRANSITIONS_FORCEDISABLED = 3;

    /// <summary>Está oculta porque se está capturando.</summary>
    public static bool HiddenForCapture => _current?._hiddenForCapture == true;

    /// <summary>
    /// Oculta la ventana para que no salga en la foto (si está a la vista). Devuelve si la ocultó;
    /// <paramref name="wasForeground"/>, si era la ventana activa.
    /// </summary>
    public static bool HideForCapture(out bool wasForeground)
    {
        wasForeground = false;
        var shell = _current;
        if (shell == null || !shell.IsVisible || shell.WindowState == WindowState.Minimized) return false;
        wasForeground = shell.IsActive;
        shell.SetTransitions(false); // sin el fundido de Windows: se iría a medias en la foto
        shell._hiddenForCapture = true;
        shell.Hide();
        return true;
    }

    /// <summary>
    /// Vuelve a mostrar la ventana si se ocultó por una captura. Sin <paramref name="activate"/>, detrás
    /// del programa que esté al frente (el del clic que cerró la captura en el lugar).
    /// </summary>
    public static void RestoreAfterCapture(bool activate)
    {
        var shell = _current;
        if (shell == null || !shell._hiddenForCapture) return;
        if (activate)
        {
            shell.BringToFront();
            return;
        }
        shell._hiddenForCapture = false;
        var front = GetForegroundWindow();
        shell.ShowActivated = false;
        shell.Show();
        shell.ShowActivated = true;
        // Maximizada, WPF la muestra con SW_SHOWMAXIMIZED, que la activa aunque ShowActivated sea false:
        // el foco vuelve al programa que lo tenía (el del clic que cerró la captura en el lugar)
        if (front != IntPtr.Zero && GetForegroundWindow() != front) SetForegroundWindow(front);
        shell.SetTransitions(true);
    }

    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr hwnd);

    void SetTransitions(bool on)
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        if (hwnd == IntPtr.Zero) return;
        int disabled = on ? 0 : 1;
        DwmSetWindowAttribute(hwnd, DWMWA_TRANSITIONS_FORCEDISABLED, ref disabled, sizeof(int));
    }

    // ------------------------------------------------------------------ ventana
    EditorShell()
    {
        Title = AppInfo.Name;
        MinWidth = 640;
        MinHeight = 420;
        Theme.Attach(this);
        UseLayoutRounding = true;

        var titleBar = BuildTitleBar();
        DockPanel.SetDock(titleBar, Dock.Top);
        _root.Children.Add(titleBar);
        _root.Children.Add(_content);
        Content = _root;
        SetupChrome();

        PreviewKeyDown += OnShellKeyDown;
        // Alt solo no hace nada (nota 19 de AGENTS.md), aunque el foco no esté dentro de un editor
        PreviewKeyUp += (s, e) => { if (e.Key == Key.System && e.SystemKey is Key.LeftAlt or Key.RightAlt) e.Handled = true; };
        StateChanged += (s, e) => { if (WindowState != WindowState.Minimized) _restoreState = WindowState; };
        Closing += (s, e) =>
        {
            _closing = true;
            foreach (var t in _tabs) t.View?.PrepareClose();
            SaveState();
            SaveBounds();
        };
        Closed += (s, e) =>
        {
            foreach (var t in _tabs) t.View?.NotifyClosed();
            if (_current == this) _current = null;
        };
    }

    /// <summary>Las capturas de las pestañas guardadas que siguen en el historial, en orden.</summary>
    static List<Session> SavedSessions()
    {
        var byId = History.List().ToDictionary(x => x.Meta.Id);
        return ShellState.Current.Pestanas.Distinct().Where(byId.ContainsKey).Select(id => byId[id]).ToList();
    }

    /// <summary>
    /// Crea la ventana (sin mostrarla) con las pestañas de la vez anterior, sin cargarlas, en el
    /// lugar de la vez anterior o a la medida de <paramref name="placeFor"/>.
    /// </summary>
    static EditorShell Create(Session placeFor)
    {
        var shell = new EditorShell();
        foreach (var s in SavedSessions()) shell.AddTab(s, shell._tabs.Count);
        shell._restoredActive = shell.Find(ShellState.Current.Activa);
        shell.PlaceFor(placeFor);
        return _current = shell;
    }

    /// <summary>Lugar al abrirse: el de la vez anterior o, la primera vez, a la medida de la captura.</summary>
    void PlaceFor(Session s)
    {
        var st = ShellState.Current;
        var screen = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop,
            SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
        // La barra de título tiene que caer en algún monitor (se pudo desconectar uno)
        if (st.Ancho > 0 && st.Alto > 0 && screen.IntersectsWith(new Rect(st.Izquierda, st.Arriba, st.Ancho, TitleBarHeight)))
        {
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = st.Izquierda;
            Top = st.Arriba;
            Width = st.Ancho;
            Height = st.Alto;
            if (st.Maximizada) WindowState = WindowState.Maximized;
            return;
        }
        var work = SystemParameters.WorkArea;
        Width = Math.Min(work.Width * 0.85, Math.Max(760, s.Meta.Width + 80));
        Height = Math.Min(work.Height * 0.9, Math.Max(480, s.Meta.Height + 180));
        Width = Math.Max(Width, Math.Min(work.Width * 0.92, 1440)); // que la barra quepa en una fila
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
    }

    void SaveBounds()
    {
        var st = ShellState.Current;
        if (!IsLoaded) return; // nunca se mostró: se queda el lugar de antes
        var b = RestoreBounds; // sin maximizar ni minimizar
        if (!b.IsEmpty && b.Width > 0 && b.Height > 0)
        {
            st.Izquierda = b.Left;
            st.Arriba = b.Top;
            st.Ancho = b.Width;
            st.Alto = b.Height;
        }
        st.Maximizada = (WindowState == WindowState.Minimized ? _restoreState : WindowState) == WindowState.Maximized;
        st.Save();
    }

    /// <summary>Qué pestañas hay, en qué orden y cuál está elegida. En cada cambio: así sobrevive a un cierre inesperado.</summary>
    void SaveState()
    {
        var st = ShellState.Current;
        // La pestaña nueva no se guarda: si es la elegida, queda anotada la de origen
        var active = _selected?.IsNew == true && _tabs.Contains(_selected.ReturnTo) ? _selected.ReturnTo : _selected;
        st.Pestanas = _clearOnClose ? new List<string>() : _tabs.Where(t => !t.IsNew).Select(t => t.Session.Meta.Id).ToList();
        st.Activa = _clearOnClose ? null : active?.Session?.Meta.Id;
        st.Save();
    }

    void BringToFront()
    {
        if (_hiddenForCapture)
        {
            // Oculta por una captura: vuelve (con la pestaña nueva, o porque se pidió abrir Popete)
            _hiddenForCapture = false;
            Show();
            SetTransitions(true);
        }
        if (WindowState == WindowState.Minimized) WindowState = _restoreState;
        Activate();
        // Al frente aunque Popete esté en segundo plano
        Topmost = true;
        Topmost = false;
    }

    void UpdateTitle()
    {
        if (_selected == null) return;
        if (_selected.IsNew)
        {
            Title = T.Actual.PestanaNuevaVentana(AppInfo.Name);
            return;
        }
        var m = _selected.Session.Meta;
        Title = T.Actual.PestanasTitulo(AppInfo.Name, m.Created, _tabs.Count(t => !t.IsNew));
    }

    // ------------------------------------------------------------------ pestañas
    Tab Find(string id) => _tabs.FirstOrDefault(t => !t.IsNew && t.Session.Meta.Id == id);

    /// <summary>
    /// El «+» y Ctrl+N: la pestaña nueva (una sola). Si ya hay una, la elige; si no, la agrega al final.
    /// Al cerrarla se vuelve a la que se estaba mirando.
    /// </summary>
    void OpenNewTab()
    {
        _selected?.View?.Touch(); // ir a la pestaña nueva es trabajar en la ventana: la captura de antes ya no se cierra sola
        var tab = _tabs.FirstOrDefault(t => t.IsNew);
        if (tab == null)
        {
            tab = AddTab(null, _tabs.Count);
            tab.Engaged = true;
            tab.ReturnTo = _selected;
        }
        Select(tab, byUser: false);
        SaveState();
    }

    Tab TabOf(EditorView view) => _tabs.FirstOrDefault(t => t.View == view);

    Tab AddTab(Session s, int index)
    {
        var tab = new Tab { Session = s };
        BuildHeader(tab);
        _tabs.Insert(index, tab);
        _strip.Children.Insert(index, tab.Header);
        LayoutTabs();
        UpdateTitle();
        return tab;
    }

    /// <summary>Saca la pestaña de la lista y de la pantalla (sin guardar ni avisar).</summary>
    void RemoveTab(Tab tab)
    {
        _tabs.Remove(tab);
        _strip.Children.Remove(tab.Header);
        if (tab.Element != null) _content.Children.Remove(tab.Element);
        LayoutTabs();
        UpdateTitle();
    }

    /// <summary>
    /// Pasa <paramref name="tab"/> al frente, creando su editor si hace falta. Si no se puede
    /// cargar, avisa, la quita y devuelve false (la elegida sigue siendo la de antes).
    /// </summary>
    /// <param name="byUser">La eligió el usuario (no es solo la que quedó al cerrar otra).</param>
    /// <param name="styleFrom">De quién toma herramienta, colores y grosor si no hay una elegida (se acaba de cerrar).</param>
    /// <param name="keepStyle">Conserva su herramienta, colores y grosor (la captura que llega del lugar, tal como estaba).</param>
    bool Select(Tab tab, bool byUser, EditorView styleFrom = null, bool keepStyle = false)
    {
        if (byUser) tab.Engaged = true;
        if (tab == _selected) return true;
        // Cambiar de pestaña a mano: cerrar una ya no vuelve a la que estaba antes de abrirla
        if (byUser) foreach (var t in _tabs) t.ReturnTo = null;
        if (tab.IsNew)
        {
            if (tab.NewView == null)
            {
                tab.NewView = new NewTabView(this) { Visibility = Visibility.Collapsed };
                _content.Children.Add(tab.NewView);
            }
        }
        else if (tab.View == null)
        {
            try
            {
                tab.View = new EditorView(this, tab.Session);
            }
            catch (Exception ex)
            {
                RemoveTab(tab);
                SaveState();
                ConfirmDialog.Inform(IsVisible ? this : null, T.Actual.PestanasNoSePudoAbrir, ex.Message);
                return false;
            }
            if (tab.AutoClose) tab.View.EnableAutoClose();
            Mount(tab);
        }

        var previous = _selected;
        previous?.View?.OnDeselected(byUser);
        if (previous?.Element != null) previous.Element.Visibility = Visibility.Collapsed;
        _selected = tab;
        tab.Element.Visibility = Visibility.Visible;
        if (tab.IsNew) tab.NewView.OnSelected();
        else tab.View.OnSelected(keepStyle ? null : previous?.View ?? styleFrom);
        RefreshHeaders();
        BringHeaderIntoView(tab);
        UpdateTitle();
        return true;
    }

    /// <summary>Pone el editor ya creado de <paramref name="tab"/> en la ventana, oculto hasta que se elija.</summary>
    void Mount(Tab tab)
    {
        tab.View.Saved += () => LoadThumb(tab); // la miniatura de la pestaña sigue a las anotaciones
        tab.View.Visibility = Visibility.Collapsed;
        _content.Children.Add(tab.View);
    }

    /// <summary>
    /// Cierra una pestaña (la captura queda en el historial). Si era la elegida, pasa a la que se
    /// estaba mirando antes de abrirla (ReturnTo) o, si no, a la vecina. Si era la última, cierra
    /// la ventana.
    /// </summary>
    /// <param name="closeWindow">Cierra también la ventana; la que sigue solo queda anotada como elegida, sin cargarla.</param>
    void CloseTab(Tab tab, bool closeWindow = false)
    {
        int index = _tabs.IndexOf(tab);
        if (index < 0 || _closing) return;
        tab.View?.PrepareClose();
        RemoveTab(tab);
        tab.View?.NotifyClosed();
        if (_tabs.Count == 0)
        {
            Close();
            return;
        }
        if (tab == _selected)
        {
            _selected = null;
            var next = tab.ReturnTo != null && _tabs.Contains(tab.ReturnTo) ? tab.ReturnTo : _tabs[Math.Min(index, _tabs.Count - 1)];
            if (closeWindow) _selected = next; // vuelve elegida la próxima vez (SaveState en Closing)
            else if (!Select(next, byUser: false, tab.View)) SelectNear(index, tab.View);
        }
        if (closeWindow) Close();
        else SaveState();
    }

    /// <summary>Elige la que quedó en <paramref name="index"/> (o la anterior), salteando las que no cargan.</summary>
    void SelectNear(int index, EditorView styleFrom)
    {
        while (_tabs.Count > 0 && !Select(_tabs[Math.Min(index, _tabs.Count - 1)], byUser: false, styleFrom)) { }
        if (_tabs.Count == 0) Close();
    }

    /// <summary>
    /// Salida rápida desde una pestaña (copiar y cerrar, cierre automático): la cierra y, si
    /// las que quedan son solo restauradas que nadie tocó, cierra también la ventana (quedan
    /// guardadas para la próxima vez).
    /// </summary>
    public void Dismiss(EditorView view)
    {
        var tab = TabOf(view);
        if (tab == null || _closing) return;
        Reopenable.Push(tab.Session.Meta.Id);
        // La pestaña nueva vacía no retiene la ventana (se va con ella, sin rastro)
        CloseTab(tab, closeWindow: !_tabs.Any(t => t != tab && t.Engaged && !t.IsNew));
    }

    /// <summary>
    /// Cerrar a mano con la × de la pestaña o Ctrl+W. Una captura recién tomada que nadie tocó se descarta
    /// con la salida rápida (como si se hubiera ido sola: vuelve el programa de antes); si no, solo la pestaña.
    /// </summary>
    void CloseTabByUser(Tab tab)
    {
        if (tab.View?.IsFreshCapture == true) Dismiss(tab.View);
        else CloseTabRemembered(tab);
    }

    /// <summary>Un cierre explícito (clic central, menú): la pestaña va a la pila de Ctrl+Shift+T.</summary>
    void CloseTabRemembered(Tab tab)
    {
        if (!_tabs.Contains(tab) || _closing) return;
        if (!tab.IsNew) Reopenable.Push(tab.Session.Meta.Id); // la pestaña nueva no es una captura: no se reabre
        CloseTab(tab);
    }

    /// <summary>
    /// Ctrl+Shift+T: reabre la última pestaña cerrada en la sesión. Saltea las que ya no están en el
    /// historial o ya están abiertas; sin ninguna, no hace nada.
    /// </summary>
    void ReopenClosed()
    {
        if (!Reopenable.Any) return;
        var byId = History.List().ToDictionary(s => s.Meta.Id);
        string id = Reopenable.Pop(x => byId.TryGetValue(x, out var s) && File.Exists(s.OriginalPath) && Find(x) == null);
        if (id != null) Open(byId[id]);
    }

    // ------------------------------------------------------------------ teclado
    /// <summary>Ctrl+N abre la pestaña nueva, Ctrl+O abre una imagen, Ctrl+V la pega, Ctrl+Shift+T reabre la última cerrada, Ctrl+W cierra, Ctrl+Tab / Ctrl+Shift+Tab cambian, Ctrl+1…8 eligen esa y Ctrl+9 la última.</summary>
    void OnShellKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.System && e.SystemKey is Key.LeftAlt or Key.RightAlt)
        {
            e.Handled = true;
            return;
        }
        if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.N)
        {
            OpenNewTab(); // el lienzo para abrir, capturar, pegar o soltar
            e.Handled = true;
            return;
        }
        if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.O && _selected != null)
        {
            OpenImageFiles();
            e.Handled = true;
            return;
        }
        // Ctrl+V pega una imagen, salvo escribiendo (la idea o un texto pegan su texto); así el InkCanvas no pega nada
        if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.V && Keyboard.FocusedElement is not TextBox && _selected != null)
        {
            PasteImage();
            e.Handled = true;
            return;
        }
        if (Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.T)
        {
            ReopenClosed();
            e.Handled = true;
            return;
        }
        if (_selected == null) return;
        var mods = Keyboard.Modifiers;
        int i = _tabs.IndexOf(_selected);
        if (mods == ModifierKeys.Control && e.Key == Key.W)
        {
            CloseTabByUser(_selected);
        }
        else if ((mods == ModifierKeys.Control || mods == (ModifierKeys.Control | ModifierKeys.Shift)) && e.Key == Key.Tab)
        {
            int step = mods.HasFlag(ModifierKeys.Shift) ? -1 : 1;
            Select(_tabs[(i + step + _tabs.Count) % _tabs.Count], byUser: true);
        }
        else if (mods == ModifierKeys.Control && e.Key >= Key.D1 && e.Key <= Key.D9)
        {
            int n = e.Key == Key.D9 ? _tabs.Count - 1 : e.Key - Key.D1;
            if (n < _tabs.Count) Select(_tabs[n], byUser: true);
        }
        else return;
        e.Handled = true;
    }
}
