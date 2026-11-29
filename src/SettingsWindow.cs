// ----------------------------------------------------------------------------
//  Ventana de ajustes
//
//  Cada opción se guarda al tocarla (ajustes.json); no hay botón "Guardar".
//  Un menú a la izquierda lleva a cada sección (Ctrl+Tab también); la última
//  es «Acerca de». Cada opción es una tarjeta; las elecciones son grupos de
//  botones segmentados, con los mismos estilos que la barra del editor, para
//  que respeten el tema claro/oscuro.
// ----------------------------------------------------------------------------
sealed class SettingsWindow : Window
{
    static SettingsWindow _open;
    static int _lastPage; // vuelve a abrir en la sección de la vez anterior (en esta sesión)

    /// <summary>Abre la ventana (una sola a la vez). <paramref name="owner"/> puede ser null (desde la bandeja).</summary>
    public static void Show(Window owner)
    {
        if (_open == null)
        {
            _open = new SettingsWindow { Owner = owner };
            _open.Closed += (s, e) => _open = null;
            _open.Show();
        }
        _open.Activate();
    }

    StackPanel _body; // la sección que se está armando: ahí van las filas
    readonly List<(RadioButton item, FrameworkElement page)> _pages = new();
    readonly StackPanel _nav = new StackPanel { Margin = new Thickness(12, 16, 12, 16) };
    readonly ScrollViewer _content = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

    SettingsWindow()
    {
        Title = T.Actual.AjustesTitulo(AppInfo.Name);
        Width = 800;
        Height = 580;
        MinWidth = 640;
        MinHeight = 420;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Theme.Attach(this);

        var s = AppSettings.Current;
        var t = T.Actual;

        Page(t.AjustesPaginaGeneral, Icons.Settings, t.AjustesGeneralDesc);
        Choice(t.AjustesModoTrabajo, new[] { (t.AjustesModoPestanas, ModoTrabajo.Pestanas), (t.AjustesModoLugar, ModoTrabajo.EnElLugar) },
            s.ModoTrabajo, v => Save(() => s.ModoTrabajo = v),
            CaptureHost.SnipHookFailed
                ? t.AjustesModoFallo
                : t.AjustesModoNota);
        Choice(t.AjustesCapturasDeOtras, new[] { (t.ComunSi, true), (t.ComunNo, false) },
            s.CapturasDeOtras, v => Save(() => s.CapturasDeOtras = v),
            t.AjustesCapturasDeOtrasNota);
        Choice(t.AjustesTema, new[] { (t.AjustesTemaClaro, ModoTema.Claro), (t.AjustesTemaOscuro, ModoTema.Oscuro), (t.AjustesIdiomaSistema, ModoTema.Sistema) },
            s.Tema, v => Theme.SetMode(v));
        StackPanel idiomaLabels = null;
        StackPanel reiniciar = null; // la nota y el botón, debajo de la elección; solo mientras el idioma difiera del de esta sesión
        Choice(t.AjustesIdioma,
            new[] { (t.AjustesIdiomaSistema, ModoIdioma.Sistema), (t.AjustesIdiomaEspanol, ModoIdioma.Espanol), (t.AjustesIdiomaIngles, ModoIdioma.Ingles) },
            s.Idioma ?? ModoIdioma.Sistema, v =>
            {
                Save(() => s.Idioma = v);
                T.Fijar(Idiomas.Resolver(v, Idiomas.CulturaWindows()));
                if (reiniciar != null) idiomaLabels.Children.Remove(reiniciar);
                reiniciar = null;
                if (T.Lang == Program.IdiomaInicial) return;
                // Después de Fijar, para que salga en el idioma nuevo
                reiniciar = new StackPanel { Margin = new Thickness(0, 6, 0, 0) };
                var nota = new TextBlock { Text = T.Actual.AjustesIdiomaNota, FontSize = 12, TextWrapping = TextWrapping.Wrap };
                nota.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
                reiniciar.Children.Add(nota);
                var boton = Ui.Btn(T.Actual.AjustesReiniciar, null, Program.Restart);
                boton.HorizontalAlignment = HorizontalAlignment.Left;
                boton.Margin = new Thickness(0, 6, 0, 0);
                reiniciar.Children.Add(boton);
                idiomaLabels.Children.Add(reiniciar);
            }, extra: labels => idiomaLabels = labels);
        Action<bool> selectStartup = null;
        selectStartup = Choice(t.BandejaIniciarConWindows, new[] { (t.ComunSi, true), (t.ComunNo, false) },
            StartupHelper.IsEnabled(), v =>
            {
                // En el MSIX, Windows puede no dejar encenderlo: se muestra cómo quedó
                if (StartupHelper.Set(v) == v) return;
                selectStartup(!v);
                ConfirmDialog.Inform(this, T.Actual.BandejaIniciarConWindows, T.Actual.AjustesInicioBloqueado);
            }, t.AjustesInicioNota);

        Page(t.AjustesPaginaDibujo, Icons.Pen, t.AjustesDibujoDesc);
        Choice(t.AjustesGrosor, new[] { (t.AjustesGrosorFino, 2.0), (t.AjustesGrosorMedio, 4.0), (t.AjustesGrosorGrueso, 8.0) },
            s.GrosorInicial, v => Save(() => s.GrosorInicial = v));
        Choice(t.AjustesRotar, new[] { (t.ComunSi, true), (t.ComunNo, false) },
            s.RotarColores, v => Save(() => s.RotarColores = v),
            t.AjustesRotarNota);
        Choice(t.AjustesSeleccion, new[] { (t.ComunNo, 0), (t.AjustesSegundos(2), 2), (t.AjustesSegundos(3), 3), (t.AjustesSegundos(5), 5), (t.AjustesSegundos(10), 10) },
            s.SegundosSeleccion, v => Save(() => s.SegundosSeleccion = v),
            t.AjustesSeleccionNota);

        Page(t.AjustesPaginaIdeas, Icons.Idea, t.AjustesIdeasDesc);
        IdeasHeaderRow();
        Choice(t.AjustesNumerar, new[] { (t.AjustesNumerarConIdea, false), (t.AjustesTodos, true) },
            s.NumerarSiempre, v => Save(() => s.NumerarSiempre = v),
            t.AjustesNumerarNota);
        Choice(t.AjustesTamanoNumeros, new[] { (t.AjustesTamanoNormal, 1.0), (t.AjustesTamanoGrande, 1.5), (t.AjustesTamanoMuyGrande, 2.0), (t.AjustesTamanoEnorme, 2.6) },
            s.TamanoNumeros, v => Save(() => s.TamanoNumeros = v));

        Page(t.AjustesPaginaCopiar, Icons.Copy, t.AjustesCopiarDesc);
        Choice(t.AjustesCerrarAlCopiar, new[] { (t.ComunSi, true), (t.ComunNo, false) },
            s.CerrarAlCopiar, v => Save(() => s.CerrarAlCopiar = v),
            t.AjustesCerrarAlCopiarNota);
        FolderRow();

        Page(t.AjustesPaginaHistorial, Icons.Recents, t.AjustesHistorialDesc);
        HotkeyRow();
        Choice(t.AjustesConservar, AppSettings.MaxCapturasOpciones.Select(n => (n > 0 ? n.ToString() : t.AjustesTodas, n)).ToArray(),
            s.MaxCapturas, v => { Save(() => s.MaxCapturas = v); CaptureHost.PruneHistory(); },
            t.AjustesConservarNota);
        ButtonRow(t.AjustesCarpetaHistorial, History.Root, Ui.Btn(t.ComunAbrir, t.AjustesAbrirExplorador, () =>
        {
            History.EnsureRoot();
            Process.Start("explorer.exe", $"\"{History.Root}\"");
        }, Icons.Folder));

        Page(t.AjustesPaginaActualizaciones, Icons.Refresh, t.AjustesActualizacionesDesc);
        UpdatesPage();

        Page(t.AjustesPaginaAcerca, Icons.Info, null);
        AboutPage();

        // Menú a la izquierda, sección a la derecha
        var navBorder = new Border { Width = 210, BorderThickness = new Thickness(0, 0, 1, 0), Child = _nav };
        navBorder.SetResourceReference(Border.BorderBrushProperty, "Borde");
        var root = new DockPanel();
        DockPanel.SetDock(navBorder, Dock.Left);
        root.Children.Add(navBorder);
        root.Children.Add(_content);
        Content = root;

        ShowPage(Math.Clamp(_lastPage, 0, _pages.Count - 1));
        PreviewKeyDown += (o, e) =>
        {
            if (e.Handled) return; // grabando el atajo
            if (e.Key == Key.Escape) Close();
            else if (e.Key == Key.Tab && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                int step = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? -1 : 1;
                ShowPage((_lastPage + step + _pages.Count) % _pages.Count);
                e.Handled = true;
            }
        };
    }

    static void Save(Action change)
    {
        change();
        try { AppSettings.Current.Save(); } catch { /* se aplica igual en esta sesión */ }
    }

    /// <summary>Empieza una sección: su entrada en el menú y su página, donde irán las filas que siguen.</summary>
    void Page(string title, string icon, string description)
    {
        _body = new StackPanel { Margin = new Thickness(28, 22, 28, 24), MaxWidth = 720, HorizontalAlignment = HorizontalAlignment.Stretch };
        _body.Children.Add(new TextBlock { Text = title, FontSize = 22, FontWeight = FontWeights.SemiBold });
        if (description != null)
        {
            var d = new TextBlock { Text = description, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) };
            d.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
            _body.Children.Add(d);
        }
        _body.Children.Add(new Border { Height = 14 });

        var label = new StackPanel { Orientation = Orientation.Horizontal };
        label.Children.Add(Ui.Icon(icon, 18));
        label.Children.Add(new TextBlock { Text = title, Margin = new Thickness(12, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        var item = new RadioButton { Content = label, GroupName = "secciones" };
        item.SetResourceReference(StyleProperty, "EstiloNavegacion");
        int index = _pages.Count;
        item.Checked += (o, e) => ShowPage(index);
        _nav.Children.Add(item);
        _pages.Add((item, _body));
    }

    void ShowPage(int index)
    {
        _lastPage = index;
        var (item, page) = _pages[index];
        item.IsChecked = true;
        if (_content.Content != page)
        {
            _content.Content = page;
            _content.ScrollToTop();
        }
    }

    /// <summary>Una opción en su tarjeta (fondo de superficie y borde, como la Configuración de Windows).</summary>
    void AddRow(UIElement row)
    {
        var card = new Border
        {
            Child = row,
            Padding = new Thickness(16, 8, 16, 8),
            Margin = new Thickness(0, 0, 0, 4),
            CornerRadius = new CornerRadius(6),
            BorderThickness = new Thickness(1),
        };
        card.SetResourceReference(Border.BackgroundProperty, "Superficie");
        card.SetResourceReference(Border.BorderBrushProperty, "Borde");
        _body.Children.Add(card);
    }

    /// <summary>Fila con etiqueta, nota opcional (recortada con «…» si no entra) y un botón a la derecha.</summary>
    void ButtonRow(string label, string note, Button button)
    {
        button.VerticalAlignment = VerticalAlignment.Center;
        var labels = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
        labels.Children.Add(new TextBlock { Text = label });
        if (note != null)
        {
            var n = new TextBlock { Text = note, FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis, ToolTip = note, Margin = new Thickness(0, 2, 0, 0) };
            n.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
            labels.Children.Add(n);
        }
        var row = new DockPanel { Margin = new Thickness(0, 6, 0, 6) };
        DockPanel.SetDock(button, Dock.Right);
        row.Children.Add(button);
        row.Children.Add(labels);
        AddRow(row);
    }

    // ------------------------------------------------------------------ actualizaciones
    /// <summary>
    /// Estado de UpdateChecker (al día, versión nueva, buscando, sin conexión) con su botón, que
    /// se rehace en cada cambio; si buscar sola, y la página de la Store. Sin el MSIX lo explica.
    /// </summary>
    void UpdatesPage()
    {
        var s = AppSettings.Current;
        var glyph = new ContentControl { Width = 32, Height = 32, Margin = new Thickness(0, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center };
        var title = new TextBlock { FontSize = 15, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap };
        var detail = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
        detail.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        var action = new ContentControl { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0) };

        void Refresh()
        {
            var t = T.Actual;
            var checker = UpdateChecker.Current;
            var state = checker?.State ?? (AppInfo.IsPackaged ? UpdateState.NotChecked : UpdateState.NotFromStore);
            string last = checker?.LastCheck is DateTime last0
                ? t.AjustesUltimaRevision(last0)
                : "";
            string installed = t.AjustesVersionInstalada(AppInfo.VersionText);
            (string icon, string brush, string head, string body) = state switch
            {
                UpdateState.NotFromStore => (Icons.Info, "TextoSecundario", t.AjustesActNoStore,
                    t.AjustesActNoStoreDetalle(installed)),
                UpdateState.Checking => (Icons.Refresh, "Acento", t.AjustesActBuscando, installed),
                UpdateState.UpToDate => (Icons.Check, "Exito", t.AjustesActAlDia, installed + last),
                UpdateState.Available => (Icons.Save, "Acento", t.AjustesActHayNueva(checker.AvailableVersion),
                    t.AjustesActHayNuevaDetalle(installed)),
                UpdateState.Installing => (Icons.Save, "Acento", t.AjustesActDescargando, t.AjustesActDescargandoDetalle),
                UpdateState.Failed => (Icons.Info, "Error", t.AjustesActFallo,
                    t.AjustesActFalloDetalle + last),
                _ => (Icons.Refresh, "TextoSecundario", t.AjustesActNunca, installed),
            };
            var iconShape = Ui.Icon(icon, 32, 2);
            iconShape.SetResourceReference(System.Windows.Documents.TextElement.ForegroundProperty, brush);
            glyph.Content = iconShape;
            title.Text = head;
            detail.Text = body;

            action.Content = state switch
            {
                UpdateState.Available => Ui.Btn(t.AjustesActActualizarAhora, t.AjustesActActualizarAhoraTip, () => checker.Install(), style: "EstiloPrimario"),
                UpdateState.NotChecked or UpdateState.UpToDate or UpdateState.Failed =>
                    Ui.Btn(t.AjustesActBuscar, t.AjustesActBuscarTip, () => _ = checker?.CheckNow(), Icons.Refresh),
                _ => null,
            };
        }

        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        texts.Children.Add(title);
        texts.Children.Add(detail);
        var status = new DockPanel { Margin = new Thickness(0, 10, 0, 10) };
        DockPanel.SetDock(glyph, Dock.Left);
        DockPanel.SetDock(action, Dock.Right);
        status.Children.Add(glyph);
        status.Children.Add(action);
        status.Children.Add(texts);
        AddRow(status);

        Action onChanged = Refresh;
        UpdateChecker.Changed += onChanged;
        Closed += (o, e) => UpdateChecker.Changed -= onChanged;
        Refresh();

        if (!AppInfo.IsPackaged) return;
        var t = T.Actual;
        Choice(t.AjustesActAuto, new[] { (t.ComunSi, true), (t.ComunNo, false) },
            s.BuscarActualizaciones, v => Save(() => s.BuscarActualizaciones = v),
            t.AjustesActAutoNota);
        ButtonRow("Microsoft Store", t.AjustesActStoreNota,
            Ui.Btn(t.ComunAbrir, t.AjustesActStoreTip, UpdateChecker.OpenStorePage, Icons.Link));
    }

    // ------------------------------------------------------------------ acerca de
    void AboutPage()
    {
        var t = T.Actual;
        // Cabecera: ícono, nombre, subtítulo y versión
        // 64 DIP: con escala de pantalla de hasta 200 %, el cuadro de 128 px o el de 256 px
        var icon = new Image { Source = AppInfo.LargeIcon(128), Width = 64, Height = 64, Margin = new Thickness(0, 0, 18, 0) };
        RenderOptions.SetBitmapScalingMode(icon, BitmapScalingMode.HighQuality);
        var names = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        names.Children.Add(new TextBlock { Text = AppInfo.Name, FontSize = 26, FontWeight = FontWeights.SemiBold });
        var sub = new TextBlock { Text = t.AjustesSubtituloAcercaDe(AppInfo.Subtitle) };
        sub.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        names.Children.Add(sub);
        var header = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 18) };
        header.Children.Add(icon);
        header.Children.Add(names);
        _body.Children.Insert(1, header); // debajo del título «Acerca de»

        string version = AppInfo.VersionText;
        string install = AppInfo.IsPackaged ? "Microsoft Store" : t.AjustesSinInstalar;
        string runtime = $".NET {Environment.Version}";
        string windows = $"Windows {Environment.OSVersion.Version}";

        InfoRow(t.AjustesVersion, version);
        InfoRow(t.AjustesAutor, AppInfo.Author);
        LinkRow(t.AjustesContacto, AppInfo.Email, "mailto:" + AppInfo.Email);
        InfoRow(t.AjustesInstalacion, install);
        InfoRow(t.AjustesSistema, $"{windows} · {runtime}");
        ButtonRow(t.AjustesDatos, AppInfo.DataRoot, Ui.Btn(t.ComunAbrir, t.AjustesAbrirExplorador, () =>
        {
            Directory.CreateDirectory(AppInfo.DataRoot);
            Process.Start("explorer.exe", $"\"{AppInfo.DataRoot}\"");
        }, Icons.Folder));

        // Acciones: copiar los datos para reportar un problema, ver las novedades (WhatsNewWindow) y la
        // intro (IntroWindow). WrapPanel: en inglés, o con letra grande, no entran en una fila.
        var actions = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
        Button copy = null;
        copy = Ui.Btn(t.AjustesCopiarInfo, t.AjustesCopiarInfoTip, () =>
        {
            var text = $"{AppInfo.Name} {version} · {install} · {windows} · {runtime}";
            copy.Content = Ui.Label(ClipboardHelper.SetText(text) ? T.Actual.AjustesCopiada : T.Actual.AjustesNoSePudoCopiar, Icons.Check);
        }, Icons.Copy);
        actions.Children.Add(copy);
        actions.Children.Add(Ui.Btn(t.AjustesNovedades, t.AjustesNovedadesTip, () => WhatsNewWindow.Show(this), Icons.Info));
        actions.Children.Add(Ui.Btn(t.AjustesVerIntro, t.AjustesVerIntroTip, () => IntroWindow.Show(this), Icons.ChevronRight));
        actions.Children.Add(Ui.Btn(t.AjustesSugerencia, t.AjustesSugerenciaTip, () => SuggestionWindow.Show(this), Icons.Idea));
        foreach (FrameworkElement b in actions.Children) b.Margin = new Thickness(0, 0, 6, 6); // separados también si pasan a otra fila
        _body.Children.Add(actions);

        var copyright = new TextBlock { Text = $"© {DateTime.Now.Year} {AppInfo.Author}", FontSize = 12, Margin = new Thickness(0, 20, 0, 0) };
        copyright.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        _body.Children.Add(copyright);
    }

    /// <summary>Fila de dato: etiqueta a la izquierda y valor (seleccionable) a la derecha.</summary>
    void InfoRow(string label, string value) => AddRow(DataRow(label, new TextBox
    {
        Text = value,
        IsReadOnly = true,
        BorderThickness = new Thickness(0),
        Background = Brushes.Transparent,
        TextAlignment = TextAlignment.Right,
        Padding = new Thickness(0),
    }));

    void LinkRow(string label, string text, string url)
    {
        var link = new System.Windows.Documents.Hyperlink(new System.Windows.Documents.Run(text)) { ToolTip = url };
        link.SetResourceReference(System.Windows.Documents.TextElement.ForegroundProperty, "Acento");
        link.Click += (o, e) => Open(url);
        AddRow(DataRow(label, new TextBlock(link) { TextAlignment = TextAlignment.Right }));
    }

    static DockPanel DataRow(string label, FrameworkElement value)
    {
        if (value is TextBox box)
        {
            box.SetResourceReference(ForegroundProperty, "Texto");
            box.SetResourceReference(TextBoxBase.CaretBrushProperty, "Texto");
        }
        value.VerticalAlignment = VerticalAlignment.Center;
        value.Margin = new Thickness(16, 0, 0, 0);
        var name = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center };
        var row = new DockPanel { Margin = new Thickness(0, 4, 0, 4) };
        DockPanel.SetDock(name, Dock.Left);
        row.Children.Add(name);
        row.Children.Add(value);
        return row;
    }

    static void Open(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception) { /* sin navegador o cliente de correo: no hay nada que hacer */ }
    }

    /// <summary>Una fila: etiqueta (y nota opcional) a la izquierda, opciones segmentadas a la derecha.</summary>
    /// <returns>Marca otra opción sin aplicarla (para mostrar el valor real si el cambio no se pudo hacer).</returns>
    Action<TValor> Choice<TValor>(string label, (string text, TValor value)[] options, TValor current, Action<TValor> apply, string note = null, Action<StackPanel> extra = null)
    {
        var buttons = new List<ToggleButton>();
        bool busy = false; // cambios hechos por código: no se aplican
        foreach (var (text, value) in options)
        {
            var b = new ToggleButton
            {
                Content = new TextBlock { Text = text, Margin = new Thickness(10, 0, 10, 0), FontSize = 12 },
                Width = double.NaN,
                MinWidth = 44,
                IsChecked = EqualityComparer<TValor>.Default.Equals(value, current),
            };
            b.SetResourceReference(StyleProperty, "EstiloSegmento");
            var v = value;
            // Checked (no Click): el ratón, el teclado y UI Automation (lectores de pantalla) lo marcan igual
            b.Checked += (s, e) =>
            {
                if (busy) return;
                busy = true;
                try { foreach (var other in buttons) other.IsChecked = other == b; }
                finally { busy = false; }
                apply(v);
            };
            // La elegida no se apaga: un clic sobre ella la deja marcada y sin volver a aplicar
            b.Unchecked += (s, e) =>
            {
                if (busy) return;
                busy = true;
                try { b.IsChecked = true; }
                finally { busy = false; }
            };
            buttons.Add(b);
        }
        var group = Ui.Group(buttons.ToArray());
        group.VerticalAlignment = VerticalAlignment.Center;

        var labels = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
        labels.Children.Add(new TextBlock { Text = label, TextWrapping = TextWrapping.Wrap });
        if (note != null)
        {
            var n = new TextBlock { Text = note, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
            n.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
            labels.Children.Add(n);
        }

        extra?.Invoke(labels);
        var row = new DockPanel { Margin = new Thickness(0, 6, 0, 6) };
        DockPanel.SetDock(group, Dock.Right);
        row.Children.Add(group);
        row.Children.Add(labels);
        AddRow(row);

        return value =>
        {
            busy = true;
            try
            {
                for (int i = 0; i < buttons.Count; i++)
                    buttons[i].IsChecked = EqualityComparer<TValor>.Default.Equals(options[i].value, value);
            }
            finally { busy = false; }
        };
    }

    /// <summary>
    /// Atajo global del historial rápido: el botón graba la combinación que se apriete (Esc
    /// cancela) y "Quitar" lo deja sin atajo. Mientras graba, el atajo actual queda en pausa
    /// para que no abra el historial. Si otro programa ya usa la combinación, lo avisa.
    /// </summary>
    void HotkeyRow()
    {
        var s = AppSettings.Current;
        bool recording = false;

        var note = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
        var record = new Button { MinWidth = 120, ToolTip = T.Actual.AjustesAtajoCambiarTip };
        record.SetResourceReference(StyleProperty, "EstiloSecundario");
        Button clear = null; // Refresh lo usa: tiene que estar asignado antes de la lambda que lo llama
        clear = Ui.Btn(T.Actual.AjustesAtajoQuitar, T.Actual.AjustesAtajoQuitarTip, () =>
        {
            Save(() => s.AtajoHistorial = null);
            Refresh();
        }, style: "EstiloPlano");
        clear.Margin = new Thickness(4, 0, 0, 0);

        void Refresh(string message = null, bool error = false)
        {
            var t = T.Actual;
            record.Content = recording ? t.AjustesAtajoGrabando : s.AtajoHistorial?.Text ?? t.AjustesAtajoNinguno;
            clear.Visibility = !recording && s.AtajoHistorial != null ? Visibility.Visible : Visibility.Collapsed;
            if (message == null && !recording && CaptureHost.HotkeyFailed)
            {
                message = t.AjustesAtajoOcupado;
                error = true;
            }
            note.Text = message ?? (recording ? t.AjustesAtajoGrabandoNota : t.AjustesAtajoAyuda);
            note.SetResourceReference(TextBlock.ForegroundProperty, error ? "Error" : "TextoSecundario");
        }

        void Finish(Hotkey chosen)
        {
            if (!recording) return;
            recording = false;
            if (chosen != null) Save(() => s.AtajoHistorial = chosen);
            CaptureHost.PauseHotkey(false); // registra el de los ajustes (y avisa si está ocupado)
            Refresh();
        }

        record.Click += (o, e) =>
        {
            recording = true;
            CaptureHost.PauseHotkey(true);
            Refresh();
        };
        PreviewKeyDown += (o, e) =>
        {
            if (!recording) return;
            e.Handled = true; // tampoco cierra la ventana con Esc
            var key = e.Key == Key.System ? e.SystemKey : e.Key; // con Alt apretado, WPF manda Key.System
            if (key == Key.Escape) Finish(null);
            else if (Hotkey.IsModifier(key)) return; // espera la tecla
            else if (new Hotkey(Keyboard.Modifiers, key) is { IsValid: true } chosen) Finish(chosen);
            else Refresh(T.Actual.AjustesAtajoInvalido, error: true);
        };
        // Al alt-tabular o cerrar a mitad de la grabación, se cancela
        Deactivated += (o, e) => Finish(null);
        Closed += (o, e) => Finish(null);
        Refresh();

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        buttons.Children.Add(record);
        buttons.Children.Add(clear);

        var labels = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
        labels.Children.Add(new TextBlock { Text = T.Actual.AjustesAtajo });
        labels.Children.Add(note);

        var row = new DockPanel { Margin = new Thickness(0, 6, 0, 6) };
        DockPanel.SetDock(buttons, Dock.Right);
        row.Children.Add(buttons);
        row.Children.Add(labels);
        AddRow(row);
    }

    /// <summary>Encabezado que va antes de la lista de ideas al copiar. Se guarda al salir del cuadro o al cerrar.</summary>
    void IdeasHeaderRow()
    {
        var s = AppSettings.Current;
        var box = new TextBox
        {
            Text = Ideas.EffectiveHeader(s.EncabezadoIdeas, T.Lang),
            Margin = new Thickness(0, 6, 0, 0),
            Padding = new Thickness(6, 4, 6, 4),
            BorderThickness = new Thickness(1),
        };
        box.SetResourceReference(BackgroundProperty, "Superficie");
        box.SetResourceReference(ForegroundProperty, "Texto");
        box.SetResourceReference(TextBoxBase.CaretBrushProperty, "Texto");
        box.SetResourceReference(BorderBrushProperty, "Borde");
        void Apply()
        {
            // Solo si cambió lo que rige: un cuadro sin tocar no reescribe lo guardado
            if (box.Text != Ideas.EffectiveHeader(s.EncabezadoIdeas, T.Lang))
                Save(() => s.EncabezadoIdeas = Ideas.HeaderToSave(box.Text, T.Lang));
        }
        box.LostKeyboardFocus += (o, e) => Apply();
        Closed += (o, e) => Apply();

        var note = new TextBlock { Text = T.Actual.AjustesEncabezadoNota, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
        note.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");

        var row = new StackPanel { Margin = new Thickness(0, 6, 0, 6) };
        row.Children.Add(new TextBlock { Text = T.Actual.AjustesEncabezado });
        row.Children.Add(note);
        row.Children.Add(box);
        AddRow(row);
    }

    /// <summary>Carpeta que propone "Guardar como".</summary>
    void FolderRow()
    {
        var path = new TextBlock
        {
            Text = AppSettings.Current.CarpetaGuardarEfectiva,
            FontSize = 12,
            TextTrimming = TextTrimming.CharacterEllipsis,
            Margin = new Thickness(0, 2, 0, 0),
        };
        path.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");

        var change = Ui.Btn(T.Actual.AjustesCambiar, T.Actual.AjustesCambiarTip, () =>
        {
            var dlg = new OpenFolderDialog { InitialDirectory = AppSettings.Current.CarpetaGuardarEfectiva };
            if (dlg.ShowDialog(this) != true) return;
            Save(() => AppSettings.Current.CarpetaGuardar = dlg.FolderName);
            path.Text = AppSettings.Current.CarpetaGuardarEfectiva;
        });
        change.VerticalAlignment = VerticalAlignment.Center;

        var labels = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
        labels.Children.Add(new TextBlock { Text = T.Actual.AjustesCarpetaGuardar });
        labels.Children.Add(path);

        var row = new DockPanel { Margin = new Thickness(0, 6, 0, 6) };
        DockPanel.SetDock(change, Dock.Right);
        row.Children.Add(change);
        row.Children.Add(labels);
        AddRow(row);
    }
}
