// ----------------------------------------------------------------------------
//  Intro del primer uso (maqueta: docs/superpowers/specs/2026-11-28-intro-maqueta.html)
//
//  Tres pasos: bienvenida con idioma y tema, modo de trabajo e «Iniciar con Windows»,
//  y cómo se usa con «Probar ahora». A la izquierda, el lienzo de Popete con una
//  ilustración por paso (IntroWindow.Escenas.cs); a la derecha, el paso y el pie.
//  Sale sola la primera vez (CaptureHost.CreateTray con Intro.Decidir) y desde
//  Ajustes › Acerca de. Cada elección se guarda al tocarla; al cerrarse por
//  cualquier camino (Omitir, Cerrar, ✕, Esc o «Probar ahora») queda como vista.
//  Cambiar el idioma rehace la ventana en el idioma nuevo, en el mismo paso: es la
//  única ventana que cambia en caliente (la bandeja sigue a T.Changed).
// ----------------------------------------------------------------------------
sealed partial class IntroWindow : Window
{
    const int Pasos = 3;
    static readonly TimeSpan AnimationTime = TimeSpan.FromMilliseconds(150);
    /// <summary>Después de cerrarse, lo que espera «Probar ahora» para que la intro ya no esté en la pantalla.</summary>
    static readonly TimeSpan RepaintDelay = TimeSpan.FromMilliseconds(250);

    static IntroWindow _open;

    /// <summary>Abre la intro (una sola a la vez). <paramref name="owner"/> puede ser null (al arrancar).</summary>
    public static void Show(Window owner)
    {
        if (_open == null)
        {
            _open = new IntroWindow(owner);
            _open.Closed += (s, e) => _open = null;
            _open.Show();
        }
        _open.Activate();
    }

    // El estado vive aquí y no en los controles: cambiar el idioma rehace todo el contenido
    int _step;
    /// <summary>Primera vez en una instalación nueva: «Iniciar con Windows» se enciende al cerrar aunque no se toque.</summary>
    readonly bool _startupDefault;
    bool _startupOn;
    bool _startupTouched; // ya se aplicó con StartupHelper.Set
    bool _startupBlocked; // Windows no dejó encenderlo
    bool _tryNow;

    FrameworkElement _sceneArt, _page; // lo que se anima al cambiar de paso

    IntroWindow(Window owner)
    {
        Title = AppInfo.Name;
        SizeToContent = SizeToContent.WidthAndHeight; // el contenido mide 760×480; la barra de título va aparte
        ResizeMode = ResizeMode.NoResize;
        // Sin dueño (al arrancar, desde la bandeja) va en la barra de tareas: si queda detrás de
        // otra ventana, hay cómo encontrarla. Con dueño (Ajustes) no hace falta.
        ShowInTaskbar = owner == null;
        if (owner != null && owner.IsVisible)
        {
            Owner = owner;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
        else WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Theme.Attach(this);

        _startupDefault = !AppSettings.HadFile && !AppSettings.Current.IntroVista;
        _startupOn = _startupDefault || StartupHelper.IsEnabled();

        Build(0);
        PreviewKeyDown += (s, e) =>
        {
            if (e.Key != Key.Escape) return;
            e.Handled = true;
            Close();
        };
        Closed += (s, e) => OnClosed();
    }

    // ------------------------------------------------------------------ armado
    /// <summary>Arma la ventana para el paso actual. <paramref name="direction"/>: 1 adelante, -1 atrás, 0 sin animación.</summary>
    void Build(int direction)
    {
        var root = new Grid { Width = 760, Height = 480 };
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(300) });
        root.ColumnDefinitions.Add(new ColumnDefinition());
        root.RowDefinitions.Add(new RowDefinition());
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var scene = SceneFrame(out _sceneArt);
        Grid.SetRowSpan(scene, 2);
        root.Children.Add(scene);

        _page = Page();
        Grid.SetColumn(_page, 1);
        root.Children.Add(_page);

        var footer = Footer();
        Grid.SetColumn(footer, 1);
        Grid.SetRow(footer, 1);
        root.Children.Add(footer);

        Content = root;
        Animate(direction);
    }

    void Go(int step)
    {
        int direction = Math.Sign(step - _step);
        _step = Math.Clamp(step, 0, Pasos - 1);
        Build(direction);
    }

    /// <summary>Un solo fundido con 8 px de desplazamiento; sin efecto si Windows apagó las animaciones.</summary>
    void Animate(int direction)
    {
        if (direction == 0 || !SystemParameters.ClientAreaAnimation) return;
        var ease = new System.Windows.Media.Animation.CubicEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut };
        foreach (var element in new[] { _sceneArt, _page })
        {
            var shift = new TranslateTransform();
            element.RenderTransform = shift;
            shift.BeginAnimation(TranslateTransform.XProperty,
                new System.Windows.Media.Animation.DoubleAnimation(8 * direction, 0, AnimationTime) { EasingFunction = ease });
            element.BeginAnimation(OpacityProperty,
                new System.Windows.Media.Animation.DoubleAnimation(0, 1, AnimationTime) { EasingFunction = ease });
        }
    }

    /// <summary>La columna derecha: progreso, título, texto y los ajustes del paso.</summary>
    FrameworkElement Page()
    {
        var t = T.Actual;
        var page = new StackPanel { Margin = new Thickness(32, 26, 32, 0) };
        System.Windows.Documents.TextElement.SetFontSize(page, 14);

        // Progreso: tres tramos de 3 px, los hechos en acento
        var progress = new Grid { Margin = new Thickness(0, 0, 0, 22) };
        for (int i = 0; i < Pasos; i++)
        {
            if (i > 0) progress.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
            progress.ColumnDefinitions.Add(new ColumnDefinition());
            var bar = new Border { Height = 3, CornerRadius = new CornerRadius(1.5) };
            bar.SetResourceReference(Border.BackgroundProperty, i <= _step ? "Acento" : "Borde");
            Grid.SetColumn(bar, i * 2);
            progress.Children.Add(bar);
        }
        page.Children.Add(progress);

        var (title, lead) = _step switch
        {
            0 => (t.IntroBienvenida, t.IntroBienvenidaTexto),
            1 => (t.IntroModoTitulo, t.IntroModoTexto),
            _ => (t.IntroProbarTitulo, t.IntroProbarTexto),
        };
        page.Children.Add(new TextBlock
        {
            Text = title,
            FontFamily = new FontFamily("Segoe UI Variable Display, Segoe UI"),
            FontSize = 26,
            FontWeight = FontWeights.SemiBold,
            LineHeight = 32,
            LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 6),
        });
        var leadText = new TextBlock
        {
            Text = lead,
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 20,
            MaxWidth = 364, // unos 46 caracteres por línea, como la maqueta
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 18),
        };
        leadText.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        page.Children.Add(leadText);

        switch (_step)
        {
            case 0: WelcomeStep(page); break;
            case 1: ModeStep(page); break;
            default: TryStep(page); break;
        }
        return page;
    }

    /// <summary>Pie: «Omitir» (o «Cerrar» en el último paso) a la izquierda, «Atrás» y «Siguiente» a la derecha.</summary>
    FrameworkElement Footer()
    {
        var t = T.Actual;
        bool last = _step == Pasos - 1;

        var link = new System.Windows.Documents.Hyperlink(new System.Windows.Documents.Run(last ? t.ComunCerrar : t.IntroOmitir))
        {
            TextDecorations = null,
        };
        link.SetResourceReference(System.Windows.Documents.TextElement.ForegroundProperty, "Acento");
        link.MouseEnter += (s, e) => link.TextDecorations = TextDecorations.Underline;
        link.MouseLeave += (s, e) => link.TextDecorations = null;
        link.Click += (s, e) => Close();
        var skip = new TextBlock(link) { FontSize = 13, VerticalAlignment = VerticalAlignment.Center };

        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        if (_step > 0) buttons.Children.Add(FooterButton(t.IntroAtras, () => Go(_step - 1), "EstiloSecundario"));
        buttons.Children.Add(FooterButton(last ? t.IntroProbarAhora : t.IntroSiguiente, () =>
        {
            if (!last) { Go(_step + 1); return; }
            _tryNow = true;
            Close();
        }, "EstiloPrimario"));

        var footer = new DockPanel { Margin = new Thickness(32, 14, 32, 18), LastChildFill = false };
        DockPanel.SetDock(skip, Dock.Left);
        DockPanel.SetDock(buttons, Dock.Right);
        footer.Children.Add(skip);
        footer.Children.Add(buttons);
        return footer;
    }

    static Button FooterButton(string text, Action action, string style)
    {
        var b = Ui.Btn(text, null, action, style: style);
        b.FontSize = 13;
        b.Padding = new Thickness(18, 0, 18, 0);
        b.Margin = new Thickness(8, 0, 0, 0);
        return b;
    }

    // ------------------------------------------------------------------ paso 1: bienvenida
    void WelcomeStep(StackPanel page)
    {
        var t = T.Actual;
        var s = AppSettings.Current;

        // Idioma: marca el de ahora; tocarlo lo guarda, cambia la bandeja (T.Changed) y rehace la intro
        var languages = new List<ToggleButton>();
        bool langBusy = false;
        foreach (var (text, lang, mode) in new[] { (t.AjustesIdiomaEspanol, "es", ModoIdioma.Espanol), (t.AjustesIdiomaIngles, "en", ModoIdioma.Ingles) })
        {
            bool on = T.Lang == lang;
            var b = new ToggleButton
            {
                Content = new TextBlock { Text = text, Margin = new Thickness(12, 0, 12, 0), FontSize = 13, FontWeight = on ? FontWeights.SemiBold : FontWeights.Normal },
                Width = double.NaN,
                MinWidth = 44,
                IsChecked = on,
            };
            b.SetResourceReference(StyleProperty, "EstiloSegmento");
            // Checked (no Click): ratón, teclado y UI Automation lo marcan igual
            b.Checked += (o, e) =>
            {
                if (langBusy || T.Lang == lang) return;
                langBusy = true;
                try
                {
                    foreach (var other in languages) if (other != b) other.IsChecked = false;
                    s.Idioma = mode;
                    Save();
                    T.Fijar(lang);
                    Build(0); // rehace la ventana con botones nuevos; los de ahora quedan sueltos
                }
                finally { langBusy = false; }
            };
            // El elegido no se apaga: se vuelve a marcar sin aplicar nada
            b.Unchecked += (o, e) =>
            {
                if (langBusy) return;
                langBusy = true;
                try { b.IsChecked = true; }
                finally { langBusy = false; }
            };
            languages.Add(b);
        }
        var group = Ui.Group(languages.ToArray());
        group.CornerRadius = new CornerRadius(6);
        group.SetResourceReference(Border.BackgroundProperty, "Fondo");
        // La nota solo es cierta mientras el idioma siga a Windows (quien ya usaba Popete tiene Español fijo)
        page.Children.Add(Card(SettingRow(t.AjustesIdioma, s.Idioma == ModoIdioma.Sistema ? t.IntroIdiomaNota : null, group)));

        // Tema: tres miniaturas; la elegida con contorno de acento
        var themes = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var (text, mode) in new[] { (t.AjustesIdiomaSistema, ModoTema.Sistema), (t.AjustesTemaClaro, ModoTema.Claro), (t.AjustesTemaOscuro, ModoTema.Oscuro) })
        {
            var option = ThemeOption(text, mode, s.Tema == mode);
            if (themes.Children.Count > 0) option.Margin = new Thickness(10, 0, 0, 0);
            themes.Children.Add(option);
        }
        page.Children.Add(Card(SettingRow(t.AjustesTema, t.IntroTemaNota, themes, top: true)));
    }

    FrameworkElement ThemeOption(string text, ModoTema mode, bool on)
    {
        // Contorno de 2 px separado 2 px de la miniatura (outline-offset): con margen negativo, no mueve nada
        var outline = new Border
        {
            Child = ThemeMiniature(mode),
            BorderThickness = new Thickness(2),
            Padding = new Thickness(2),
            CornerRadius = new CornerRadius(9),
            Margin = new Thickness(-4),
            HorizontalAlignment = HorizontalAlignment.Center,
            BorderBrush = Brushes.Transparent,
        };
        if (on) outline.SetResourceReference(Border.BorderBrushProperty, "Acento");

        var label = new TextBlock
        {
            Text = text,
            FontSize = 12,
            FontWeight = on ? FontWeights.SemiBold : FontWeights.Normal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 4, 0, 0),
        };
        label.SetResourceReference(TextBlock.ForegroundProperty, on ? "Texto" : "TextoSecundario");

        var option = new StackPanel { MinWidth = 74 };
        option.Children.Add(outline);
        option.Children.Add(label);
        return Pressable(option, text, on, () =>
        {
            if (AppSettings.Current.Tema != mode) Theme.SetMode(mode); // guarda y se ve al momento
            Build(0);
        });
    }

    /// <summary>
    /// Miniatura de 64×42 de un tema: fondo, barra y una tarjeta; «Como Windows», mitad clara y mitad
    /// oscura. Colores fijos (los de Theme.Apply): muestran cómo se ve cada tema, sea cual sea el
    /// actual. Es la única excepción a la nota 11; el borde sí va por recurso.
    /// </summary>
    static FrameworkElement ThemeMiniature(ModoTema mode)
    {
        Color lightBack = Color.FromRgb(0xF3, 0xF4, 0xF6), lightBar = Color.FromRgb(0xE4, 0xE6, 0xEA), lightCard = Colors.White;
        Color darkBack = Color.FromRgb(0x26, 0x27, 0x2B), darkBar = Color.FromRgb(0x1C, 0x1D, 0x20), darkCard = Color.FromRgb(0x32, 0x33, 0x38);
        Brush Paint(Color light, Color dark, double width, double height) => mode switch
        {
            ModoTema.Claro => new SolidColorBrush(light),
            ModoTema.Oscuro => new SolidColorBrush(dark),
            _ => Split(light, dark, width, height),
        };

        var bar = new Border { Height = 9, CornerRadius = new CornerRadius(4, 4, 0, 0), Background = Paint(lightBar, darkBar, 62, 9) };
        var card = new Border { Margin = new Thickness(8, 5, 8, 5), CornerRadius = new CornerRadius(2), Background = Paint(lightCard, darkCard, 46, 21) };
        if (mode == ModoTema.Claro)
        {
            card.BorderBrush = new SolidColorBrush(Color.FromRgb(0xE1, 0xE3, 0xE8));
            card.BorderThickness = new Thickness(1);
        }
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(9) });
        grid.RowDefinitions.Add(new RowDefinition());
        Grid.SetRow(card, 1);
        grid.Children.Add(bar);
        grid.Children.Add(card);

        var mini = new Border
        {
            Child = grid,
            Width = 64,
            Height = 42,
            CornerRadius = new CornerRadius(5),
            BorderThickness = new Thickness(1),
            Background = Paint(lightBack, darkBack, 64, 42),
        };
        mini.SetResourceReference(Border.BorderBrushProperty, "Borde");
        return mini;
    }

    /// <summary>Como linear-gradient(105deg, claro 50 %, oscuro 50 %): un corte casi vertical, algo inclinado, en el centro.</summary>
    static Brush Split(Color left, Color right, double width, double height)
    {
        double angle = 105 * Math.PI / 180;
        var direction = new Vector(Math.Sin(angle), -Math.Cos(angle)) * width; // hacia la derecha y un poco hacia abajo
        var center = new Point(width / 2, height / 2);
        return new LinearGradientBrush
        {
            MappingMode = BrushMappingMode.Absolute,
            StartPoint = center - direction,
            EndPoint = center + direction,
            GradientStops =
            {
                new GradientStop(left, 0),
                new GradientStop(left, 0.5),
                new GradientStop(right, 0.5),
                new GradientStop(right, 1),
            },
        };
    }

    // ------------------------------------------------------------------ paso 2: modo de trabajo
    void ModeStep(StackPanel page)
    {
        var t = T.Actual;
        var modes = new Grid { Margin = new Thickness(0, 0, 0, 10) };
        modes.ColumnDefinitions.Add(new ColumnDefinition());
        modes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
        modes.ColumnDefinitions.Add(new ColumnDefinition());
        var inPlace = ModeCard(ModoTrabajo.EnElLugar, t.AjustesModoLugar, t.IntroModoLugarDesc, InPlaceIllustration());
        var tabs = ModeCard(ModoTrabajo.Pestanas, t.AjustesModoPestanas, t.IntroModoPestanasDesc, TabsIllustration());
        Grid.SetColumn(tabs, 2);
        modes.Children.Add(inPlace);
        modes.Children.Add(tabs);
        page.Children.Add(modes);

        // Iniciar con Windows: se aplica al tocarlo; si Windows no lo deja, muestra cómo quedó y por qué
        var labels = Labels(t.BandejaIniciarConWindows, t.IntroInicioNota);
        if (_startupBlocked)
        {
            var blocked = new TextBlock { Text = t.AjustesInicioBloqueado, FontSize = 12, LineHeight = 16, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) };
            blocked.SetResourceReference(TextBlock.ForegroundProperty, "Error");
            labels.Children.Add(blocked);
        }
        page.Children.Add(Card(Row(labels, StartupSwitch(), top: false)));
    }

    FrameworkElement ModeCard(ModoTrabajo mode, string title, string description, FrameworkElement illustration)
    {
        bool on = AppSettings.Current.ModoTrabajo == mode;

        var picture = new Border
        {
            Child = illustration,
            Height = 58,
            CornerRadius = new CornerRadius(4),
            Margin = new Thickness(0, 0, 0, 8),
            ClipToBounds = true,
        };
        picture.SetResourceReference(Border.BackgroundProperty, "Fondo");

        // Radio: anillo fino sin elegir, grueso de acento elegido
        var radio = new System.Windows.Shapes.Ellipse { Width = 14, Height = 14, StrokeThickness = on ? 4 : 1.5, VerticalAlignment = VerticalAlignment.Center };
        radio.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, on ? "Acento" : "TextoSecundario");
        var name = new StackPanel { Orientation = Orientation.Horizontal };
        name.Children.Add(radio);
        name.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, Margin = new Thickness(6, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });

        var desc = new TextBlock { Text = description, FontSize = 12, LineHeight = 16, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
        desc.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");

        var body = new StackPanel();
        body.Children.Add(picture);
        body.Children.Add(name);
        body.Children.Add(desc);

        // Elegida: borde de acento de 2 px (el relleno compensa para que no se mueva nada)
        var card = new Border
        {
            Child = body,
            CornerRadius = new CornerRadius(6),
            BorderThickness = new Thickness(on ? 2 : 1),
            Padding = new Thickness(on ? 9 : 10),
        };
        card.SetResourceReference(Border.BackgroundProperty, "Superficie");
        card.SetResourceReference(Border.BorderBrushProperty, on ? "Acento" : "Borde");
        return Pressable(card, title, on, () =>
        {
            if (AppSettings.Current.ModoTrabajo == mode) return;
            AppSettings.Current.ModoTrabajo = mode;
            Save(); // AppSettings.Changed: CaptureHost pone o quita el atajo Win+Shift+S
            Build(0);
        });
    }

    /// <summary>Interruptor como el de Windows 11: relleno de acento encendido, solo el contorno apagado.</summary>
    FrameworkElement StartupSwitch()
    {
        var knob = new System.Windows.Shapes.Ellipse
        {
            Width = 12,
            Height = 12,
            HorizontalAlignment = _startupOn ? HorizontalAlignment.Right : HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(_startupOn ? 0 : 3, 0, _startupOn ? 4 : 0, 0),
        };
        knob.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, _startupOn ? "TextoSobreAcento" : "TextoSecundario");
        var track = new Border
        {
            Child = knob,
            Width = 40,
            Height = 20,
            CornerRadius = new CornerRadius(10),
            BorderThickness = new Thickness(_startupOn ? 0 : 1),
            ToolTip = T.Actual.BandejaIniciarConWindows,
        };
        if (_startupOn) track.SetResourceReference(Border.BackgroundProperty, "Acento");
        else
        {
            track.Background = Brushes.Transparent; // que el clic llegue también al centro
            track.SetResourceReference(Border.BorderBrushProperty, "TextoSecundario");
        }
        var button = Pressable(track, T.Actual.BandejaIniciarConWindows, _startupOn, () =>
        {
            bool wanted = !_startupOn;
            _startupTouched = true;
            _startupOn = StartupHelper.Set(wanted);
            _startupBlocked = _startupOn != wanted;
            Build(0);
        });
        button.VerticalAlignment = VerticalAlignment.Center;
        return button;
    }

    /// <summary>
    /// Un botón sin aspecto propio alrededor de <paramref name="content"/>: se toca con el ratón, con
    /// Tab + Espacio/Enter y con UI Automation (lectores de pantalla), con su nombre y si está elegido.
    /// </summary>
    static Button Pressable(FrameworkElement content, string name, bool selected, Action action)
    {
        var template = new ControlTemplate(typeof(Button));
        template.VisualTree = new FrameworkElementFactory(typeof(ContentPresenter));
        var button = new Button { Content = content, Template = template, Cursor = Cursors.Hand };
        System.Windows.Automation.AutomationProperties.SetName(button, name);
        if (selected) System.Windows.Automation.AutomationProperties.SetItemStatus(button, T.Actual.ComunElegido);
        button.Click += (s, e) => action();
        return button;
    }

    // ------------------------------------------------------------------ paso 3: probar
    void TryStep(StackPanel page)
    {
        var t = T.Actual;
        var steps = new[]
        {
            (t.IntroPaso1, new[] { "Win", "Shift", "S" }, t.IntroPaso1Nota),
            (t.IntroPaso2, Array.Empty<string>(), t.IntroPaso2Nota),
            (t.IntroPaso3, new[] { "Ctrl", "C" }, t.IntroPaso3Nota),
        };
        var list = new StackPanel();
        for (int i = 0; i < steps.Length; i++)
        {
            var (text, keys, note) = steps[i];

            var number = new Border
            {
                Width = 22,
                Height = 22,
                CornerRadius = new CornerRadius(11),
                BorderThickness = new Thickness(1),
                VerticalAlignment = VerticalAlignment.Top,
                Child = new TextBlock
                {
                    Text = (i + 1).ToString(),
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                },
            };
            number.SetResourceReference(Border.BackgroundProperty, "Superficie");
            number.SetResourceReference(Border.BorderBrushProperty, "Borde");

            var texts = new StackPanel();
            texts.Children.Add(WithKeys(text, keys));
            var small = new TextBlock { Text = note, FontSize = 12, TextWrapping = TextWrapping.Wrap };
            small.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
            texts.Children.Add(small);
            Grid.SetColumn(texts, 2);

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(26) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.Children.Add(number);
            grid.Children.Add(texts);

            var row = new Border
            {
                Child = grid,
                Padding = new Thickness(0, 9, 0, 9),
                BorderThickness = new Thickness(0, 0, 0, i < steps.Length - 1 ? 1 : 0),
            };
            row.SetResourceReference(Border.BorderBrushProperty, "Borde");
            list.Children.Add(row);
        }
        page.Children.Add(list);
    }

    /// <summary>Un texto con «{0}» donde van las teclas, dibujadas con Ui.Keycap.</summary>
    static TextBlock WithKeys(string text, string[] keys)
    {
        var block = new TextBlock { TextWrapping = TextWrapping.Wrap, LineHeight = 22 };
        int at = text.IndexOf("{0}", StringComparison.Ordinal);
        if (at < 0 || keys.Length == 0)
        {
            block.Text = text.Replace("{0}", "");
            return block;
        }
        block.Inlines.Add(new System.Windows.Documents.Run(text[..at]));
        for (int i = 0; i < keys.Length; i++)
        {
            if (i > 0) block.Inlines.Add(new System.Windows.Documents.Run(" "));
            var key = Ui.Keycap(keys[i]);
            key.MinWidth = 20;
            if (key.Child is TextBlock label)
            {
                label.FontSize = 12;
                label.FontWeight = FontWeights.SemiBold;
                label.HorizontalAlignment = HorizontalAlignment.Center;
            }
            block.Inlines.Add(new System.Windows.Documents.InlineUIContainer(key) { BaselineAlignment = BaselineAlignment.Center });
        }
        block.Inlines.Add(new System.Windows.Documents.Run(text[(at + 3)..]));
        return block;
    }

    // ------------------------------------------------------------------ piezas comunes
    /// <summary>Tarjeta de ajuste, como AddRow de Ajustes: superficie, borde y esquinas de 6.</summary>
    static Border Card(UIElement child)
    {
        var card = new Border
        {
            Child = child,
            Padding = new Thickness(14, 12, 14, 12),
            Margin = new Thickness(0, 0, 0, 8),
            CornerRadius = new CornerRadius(6),
            BorderThickness = new Thickness(1),
        };
        card.SetResourceReference(Border.BackgroundProperty, "Superficie");
        card.SetResourceReference(Border.BorderBrushProperty, "Borde");
        return card;
    }

    /// <summary>Etiqueta en semibold con su nota debajo (opcional).</summary>
    static StackPanel Labels(string label, string note)
    {
        var labels = new StackPanel();
        labels.Children.Add(new TextBlock { Text = label, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
        if (note != null)
        {
            var n = new TextBlock { Text = note, FontSize = 12, LineHeight = 16, TextWrapping = TextWrapping.Wrap };
            n.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
            labels.Children.Add(n);
        }
        return labels;
    }

    static DockPanel SettingRow(string label, string note, FrameworkElement control, bool top = false) =>
        Row(Labels(label, note), control, top);

    /// <summary>Etiquetas a la izquierda y el control a la derecha, centrados o arriba.</summary>
    static DockPanel Row(FrameworkElement labels, FrameworkElement control, bool top)
    {
        var align = top ? VerticalAlignment.Top : VerticalAlignment.Center;
        labels.VerticalAlignment = align;
        control.VerticalAlignment = align;
        control.Margin = new Thickness(14, control.Margin.Top, control.Margin.Right, control.Margin.Bottom);
        var row = new DockPanel();
        DockPanel.SetDock(control, Dock.Right);
        row.Children.Add(control);
        row.Children.Add(labels);
        return row;
    }

    static void Save()
    {
        try { AppSettings.Current.Save(); } catch { /* se aplica igual en esta sesión */ }
    }

    // ------------------------------------------------------------------ al cerrar
    void OnClosed()
    {
        // Antes que nada: en una instalación nueva se enciende aunque no se haya llegado al paso 2
        if (_startupDefault && !_startupTouched)
        {
            try { StartupHelper.Set(true); }
            catch (Exception ex) { AppInfo.LogError(ex); }
        }
        AppSettings.Current.IntroVista = true;
        Save();
        if (!_tryNow) return;

        // Que la pantalla se repinte sin la intro antes de sacarle la foto (ScreenSnip)
        var timer = new DispatcherTimer { Interval = RepaintDelay };
        timer.Tick += (s, e) =>
        {
            timer.Stop();
            StartCapture();
        };
        timer.Start();
    }

    /// <summary>«Probar ahora»: en el lugar, la selección de Popete; en pestañas, Recortes (la captura llega por el portapapeles).</summary>
    static void StartCapture()
    {
        if (AppSettings.Current.ModoTrabajo == ModoTrabajo.EnElLugar)
        {
            ScreenSnip.Start();
            return;
        }
        try { Process.Start(new ProcessStartInfo("ms-screenclip:") { UseShellExecute = true }); }
        catch (Exception ex) { AppInfo.LogError(ex); }
    }
}
