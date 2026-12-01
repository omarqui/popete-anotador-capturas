// ----------------------------------------------------------------------------
//  Editor — barra de herramientas, barra de estado y selección de herramienta
// ----------------------------------------------------------------------------
sealed partial class EditorView
{
    /// <summary>Grosores de la barra (teclas 1 a 3).</summary>
    static readonly double[] SizePresets = { 2, 4, 8 };

    readonly Dictionary<Tool, ToggleButton> _toolButtons = new Dictionary<Tool, ToggleButton>();
    readonly List<(ToggleButton button, Color color)> _swatches = new List<(ToggleButton, Color)>();
    readonly List<(ToggleButton button, double size)> _sizeButtons = new List<(ToggleButton, double)>();
    readonly TextBlock _sizeText = new TextBlock { VerticalAlignment = VerticalAlignment.Center, FontSize = 12, MinWidth = 34, Margin = new Thickness(8, 0, 0, 0) };
    readonly TextBlock _status = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis };
    readonly TextBlock _saveText = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 0) };
    readonly TextBlock _zoomText = new TextBlock { VerticalAlignment = VerticalAlignment.Center, MinWidth = 44, TextAlignment = TextAlignment.Center };
    FrameworkElement _saveIcon;
    ToggleButton _recentsButton;
    Button _copyButton;
    TextBlock _copyLabel;

    // ------------------------------------------------------------------ barra de herramientas
    FrameworkElement BuildToolbar()
    {
        // Izquierda: se reparte en varias filas si la ventana es angosta.
        var left = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
        left.Children.Add(BuildToolGroup()); // el usuario elige cuáles y en qué orden (EditorView.ToolOrder.cs)

        left.Children.Add(Ui.Divider());

        var colors = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        foreach (var (c, name) in Palette)
        {
            var sw = new ToggleButton { Background = new SolidColorBrush(c), ToolTip = name };
            System.Windows.Automation.AutomationProperties.SetName(sw, name);
            sw.SetResourceReference(StyleProperty, "EstiloMuestra");
            var color = c;
            sw.Click += (s, e) => SetColor(color);
            _swatches.Add((sw, c));
            colors.Children.Add(sw);
        }
        left.Children.Add(colors);

        left.Children.Add(Ui.Divider());

        var sizes = new List<UIElement>();
        string[] names = { T.Actual.AjustesGrosorFino, T.Actual.AjustesGrosorMedio, T.Actual.AjustesGrosorGrueso };
        for (int i = 0; i < SizePresets.Length; i++)
        {
            double size = SizePresets[i];
            double dot = new[] { 4.0, 7, 10 }[i];
            var dotEl = new System.Windows.Shapes.Ellipse { Width = dot, Height = dot };
            dotEl.SetBinding(System.Windows.Shapes.Shape.FillProperty, new System.Windows.Data.Binding
            {
                Path = new PropertyPath(System.Windows.Documents.TextElement.ForegroundProperty),
                RelativeSource = System.Windows.Data.RelativeSource.Self,
            });
            var tip = T.Actual.BarraGrosorTip(names[i], size);
            var b = new ToggleButton { Content = dotEl, ToolTip = tip };
            System.Windows.Automation.AutomationProperties.SetName(b, tip);
            b.SetResourceReference(StyleProperty, "EstiloSegmento");
            b.Click += (s, e) => SetSize(size);
            _sizeButtons.Add((b, size));
            sizes.Add(b);
        }
        var sizeRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        sizeRow.Children.Add(Ui.Group(sizes.ToArray()));
        _sizeText.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        sizeRow.Children.Add(_sizeText);
        left.Children.Add(sizeRow);

        left.Children.Add(Ui.Divider());

        var edit = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        edit.Children.Add(Ui.IconBtn(Icons.Undo, T.Actual.BarraDeshacerTip, Undo));
        edit.Children.Add(Ui.IconBtn(Icons.Redo, T.Actual.BarraRehacerTip, Redo));
        edit.Children.Add(Ui.IconBtn(Icons.Trash, T.Actual.BarraQuitarAnotaciones, ClearAll));
        left.Children.Add(edit);

        // Derecha: vista y acciones finales.
        var right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };

        _recentsButton = new ToggleButton { Content = Ui.Icon(Icons.Recents), ToolTip = T.Actual.BarraRecientesTip };
        System.Windows.Automation.AutomationProperties.SetName(_recentsButton, T.Actual.BarraRecientes);
        _recentsButton.SetResourceReference(StyleProperty, "EstiloHerramienta");
        _recentsButton.Click += (s, e) => ToggleRecents(_recentsButton.IsChecked == true);
        right.Children.Add(_recentsButton);

        // Sin botón de tema (2026-11-07): se cambia en Ajustes › General
        right.Children.Add(Ui.Divider());

        // Guardar como no tiene botón: queda con Ctrl+S.
        // "Copiar y cerrar" o "Copiar", según AppSettings.CerrarAlCopiar (UpdateCopyButton)
        var copyClose = Ui.Btn("", "", () => CopyAndMaybeClose(), Icons.Check, "EstiloPrimario");
        _copyButton = copyClose;
        _copyLabel = (TextBlock)((StackPanel)copyClose.Content).Children[1];
        UpdateCopyButton();
        Action onSettings = UpdateCopyButton;
        AppSettings.Changed += onSettings;
        Closed += (s, e) => AppSettings.Changed -= onSettings;
        var chip = new Border
        {
            Child = new TextBlock { Text = "Ctrl+C", FontSize = 11, FontWeight = FontWeights.Normal },
            Background = new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF)),
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(6, 1, 6, 1),
            Margin = new Thickness(8, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
        };
        ((StackPanel)copyClose.Content).Children.Add(chip);
        right.Children.Add(copyClose);

        var dock = new DockPanel { Margin = new Thickness(12, 8, 12, 8) };
        DockPanel.SetDock(right, Dock.Right);
        dock.Children.Add(right);
        dock.Children.Add(left);

        var border = new Border { Child = dock, BorderThickness = new Thickness(0, 0, 0, 1) };
        border.SetResourceReference(Border.BorderBrushProperty, "Borde");
        return border;
    }

    // ------------------------------------------------------------------ otras herramientas
    // Las herramientas que no están en la barra (de fábrica: resaltador, línea, rectángulo, óvalo
    // y texto) y "texto con fondo" van en un menú para que la barra quede corta. El botón muestra
    // la herramienta del menú que esté activa (y queda marcado); si no hay ninguna, un ícono
    // genérico. Las teclas de todas siguen funcionando.
    ToggleButton _moreButton;

    ToggleButton BuildMoreTools()
    {
        _moreButton = new ToggleButton { Width = 48, Tag = MoreSlot, ContextMenu = BarContextMenu(null) };
        System.Windows.Automation.AutomationProperties.SetName(_moreButton, T.Actual.BarraOtras);
        _moreButton.SetResourceReference(StyleProperty, "EstiloHerramienta");

        var menu = new ContextMenu { Placement = PlacementMode.Bottom, PlacementTarget = _moreButton };
        menu.Closed += (s, e) => UpdateMoreButton();
        RefocusAfter(menu);
        _moreButton.Click += (s, e) =>
        {
            UpdateMoreButton(); // el clic no cambia la marca: la pone la herramienta activa
            FillMoreMenu(menu);
            menu.IsOpen = true;
        };
        UpdateMoreButton();
        return _moreButton;
    }

    /// <summary>Arma el menú "Otras" con lo que no está en la barra (cambia si se la reorganiza).</summary>
    void FillMoreMenu(ContextMenu menu)
    {
        menu.Items.Clear();
        foreach (var (tool, icon, name, key, _) in MenuTools())
        {
            var item = new MenuItem
            {
                Header = MenuHeader(icon, name, ToolKeysText(tool)),
                IsChecked = _tool == tool,
                ToolTip = T.Actual.BarraOtrasMenuTip,
            };
            var t = tool;
            item.Click += (s, e) => SetTool(t);
            item.PreviewMouseRightButtonUp += (s, e) =>
            {
                e.Handled = true;
                MoveToBar(t);
                FillMoreMenu(menu); // el menú sigue abierto, sin ella
            };
            menu.Items.Add(item);
        }
        if (menu.Items.Count > 0) menu.Items.Add(MenuSeparator());

        // "Texto con fondo": los textos nuevos salen como etiqueta de color
        var label = new MenuItem
        {
            Header = MenuHeader(Icons.TextLabel, T.Actual.BarraTextoConFondo, ""),
            IsCheckable = true,
            IsChecked = AppSettings.Current.TextoConFondo,
            ToolTip = T.Actual.BarraTextoConFondoTip,
        };
        label.Click += (s, e) => SetLabelMode(label.IsChecked);
        menu.Items.Add(label);

        menu.Items.Add(MenuSeparator());
        var hint = new TextBlock
        {
            Text = T.Actual.BarraOrdenarAyuda,
            FontSize = 11,
        };
        hint.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        menu.Items.Add(new MenuItem { Header = hint, IsEnabled = false });
    }

    /// <summary>
    /// Al cerrarse, el menú deja el foco en la ventana y no en el editor: las teclas siguientes
    /// (Esc, las de las herramientas) no le llegarían hasta un clic en el lienzo. Si la ventana
    /// sigue activa y nadie más tomó el foco (el campo de una idea, un diálogo), vuelve al editor.
    /// </summary>
    void RefocusAfter(ContextMenu menu)
    {
        menu.Closed += (s, e) => Dispatcher.InvokeAsync(() =>
        {
            if (_owner.Window.IsActive && !IsKeyboardFocusWithin) Focus();
        }, DispatcherPriority.Input);
    }

    static Separator MenuSeparator()
    {
        var line = new FrameworkElementFactory(typeof(Border));
        line.SetValue(HeightProperty, 1.0);
        line.SetValue(MarginProperty, new Thickness(8, 4, 8, 4));
        line.SetResourceReference(Border.BackgroundProperty, "Borde");
        return new Separator { Template = new ControlTemplate(typeof(Separator)) { VisualTree = line } };
    }

    /// <summary>Ícono de la herramienta del menú activa (o el genérico) con una flechita.</summary>
    void UpdateMoreButton()
    {
        if (_moreButton == null) return;
        var inMenu = MenuTools().ToList();
        var names = inMenu.Select(m => $"{char.ToLower(m.name[0])}{m.name[1..]} ({m.key})").Append(T.Actual.BarraTextoConFondoMin);
        _moreButton.ToolTip = T.Actual.BarraOtrasTip(string.Join(", ", names));
        var active = inMenu.FirstOrDefault(m => m.tool == _tool);
        var content = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        content.Children.Add(Ui.Icon(active.icon ?? Icons.Shapes));
        var chevron = Ui.Icon(Icons.ChevronDown, 12, 2);
        chevron.Margin = new Thickness(1, 2, 0, 0);
        content.Children.Add(chevron);
        _moreButton.Content = content;
        _moreButton.IsChecked = active.icon != null;
    }

    /// <summary>Fila del menú: ícono, nombre y tecla.</summary>
    static FrameworkElement MenuHeader(string icon, string name, string key)
    {
        var grid = new Grid { MinWidth = 180 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(28) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var iconEl = Ui.Icon(icon, 18);
        grid.Children.Add(iconEl);
        var text = new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);
        var keyText = new TextBlock { Text = key, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0) };
        keyText.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        Grid.SetColumn(keyText, 2);
        grid.Children.Add(keyText);
        return grid;
    }

    /// <summary>
    /// "Texto con fondo": los textos nuevos salen como etiqueta de color. Si hay textos
    /// seleccionados, también se les aplica (con deshacer). El estado se recuerda en los ajustes.
    /// </summary>
    void SetLabelMode(bool on)
    {
        AppSettings.Current.TextoConFondo = on;
        try { AppSettings.Current.Save(); } catch { /* se aplica igual en esta sesión */ }

        var changed = _selectedTexts.OfType<NoteText>().Where(nt => nt.Fondo != on).ToList();
        if (changed.Count > 0)
        {
            foreach (var nt in changed) nt.Fondo = on;
            PushUndo(new ActionChange(
                () => changed.ForEach(nt => nt.Fondo = !on),
                () => changed.ForEach(nt => nt.Fondo = on)));
            Dispatcher.InvokeAsync(UpdateSelectionVisual, DispatcherPriority.Loaded); // cambia de tamaño
        }
    }

    /// <summary>El botón dice lo que hace según "Cerrar el editor al copiar" (cambia en caliente desde Ajustes).</summary>
    void UpdateCopyButton()
    {
        bool close = AppSettings.Current.CerrarAlCopiar;
        // En el lugar este botón no se ve: la barra flotante tiene su «Copiar» (EditorView.PlaceBar.cs)
        _copyLabel.Text = close ? T.Actual.BarraCopiarCerrar : T.Actual.BarraCopiar;
        _copyButton.ToolTip = close
            ? T.Actual.BarraCopiarCerrarTip
            : T.Actual.BarraCopiarTip;
    }

    // ------------------------------------------------------------------ barra de estado
    FrameworkElement BuildStatusBar()
    {
        _saveIcon = Ui.Icon(Icons.Check, 14, 2.25);
        _saveIcon.Visibility = Visibility.Collapsed;
        _saveIcon.SetResourceReference(System.Windows.Documents.TextElement.ForegroundProperty, "Exito");
        _saveText.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        _status.SetResourceReference(TextBlock.ForegroundProperty, "Texto");

        var left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        left.Children.Add(_saveIcon);
        left.Children.Add(_saveText);
        left.Children.Add(_status);

        var hints = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        foreach (var (key, text) in new[] { ("Ctrl+Z", T.Actual.BarraAyudaDeshacer), ("Tab", T.Actual.BarraAyudaAnterior), (T.Actual.ComunTeclaEspacio, T.Actual.BarraAyudaHerramientas), ("− +", T.Actual.BarraAyudaGrosor), (T.Actual.ComunTeclaSupr, T.Actual.BarraAyudaBorrar) })
        {
            hints.Children.Add(Ui.Keycap(key));
            var t = new TextBlock { Text = text, Margin = new Thickness(6, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center };
            t.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
            hints.Children.Add(t);
        }

        var zoom = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        zoom.Children.Add(Ui.Btn("−", T.Actual.BarraAlejarTip, () => StepZoom(-1), style: "EstiloPlano"));
        zoom.Children.Add(_zoomText);
        zoom.Children.Add(Ui.Btn("+", T.Actual.BarraAcercarTip, () => StepZoom(1), style: "EstiloPlano"));
        zoom.Children.Add(Ui.Btn(T.Actual.BarraAjustar, T.Actual.BarraAjustarTip, FitZoom, style: "EstiloPlano"));
        zoom.Children.Add(Ui.Btn("1:1", T.Actual.BarraTamanoReal, () => SetZoom(1 / DpiScale()), style: "EstiloPlano"));
        var settings = Ui.IconBtn(Icons.Settings, T.Actual.BarraAjustes, () => SettingsWindow.Show(_owner.Window));
        settings.Width = settings.Height = 28;
        settings.Margin = new Thickness(6, 0, 0, 0);
        zoom.Children.Add(settings);

        _uncropButton = Ui.Btn(T.Actual.BarraQuitarRecorte, T.Actual.BarraQuitarRecorteTip, RemoveCrop, Icons.Crop, "EstiloPlano");
        _uncropButton.Margin = new Thickness(0, 0, 8, 0);
        _uncropButton.Visibility = IsCropped ? Visibility.Visible : Visibility.Collapsed;
        zoom.Children.Insert(0, _uncropButton);
        zoom.Children.Insert(0, BuildIdeasButton()); // «N ideas» (EditorView.Ideas.cs)

        var bar = new DockPanel { Margin = new Thickness(12, 0, 8, 0), Height = 32, LastChildFill = true };
        DockPanel.SetDock(left, Dock.Left);
        DockPanel.SetDock(zoom, Dock.Right);
        bar.Children.Add(left);
        bar.Children.Add(zoom);
        bar.Children.Add(hints);

        var border = new Border { Child = bar, BorderThickness = new Thickness(0, 1, 0, 0) };
        border.SetResourceReference(Border.BorderBrushProperty, "Borde");
        return border;
    }

    void ShowSaved(string text, bool ok)
    {
        _saveIcon.Visibility = ok ? Visibility.Visible : Visibility.Collapsed;
        _saveText.Text = text;
        if (InPlace && !ok) _status.Text = text; // la barra en el lugar no muestra «Guardado», pero sí los errores
    }

    // ------------------------------------------------------------------ herramientas, color y grosor
    void SetTool(Tool t)
    {
        // Volver a tocar Recortar (botón o C) es como Enter: aplica y vuelve a la anterior
        if (t == Tool.Crop && _cropMode)
        {
            ConfirmCrop();
            return;
        }
        CommitText();
        var previous = _tool;
        _tool = t;
        TouchRecentTool(t); // para Tab (EditorView.ToolKeys.cs)
        foreach (var kv in _toolButtons) kv.Value.IsChecked = kv.Key == t;
        UpdateMoreButton();
        if (_cropMode && t != Tool.Crop) EndCropMode();      // aplica el marco si cambió
        if (!_cropMode && t == Tool.Crop) BeginCropMode(previous);

        // Elegir una herramienta de dibujo es para dibujar algo nuevo: se suelta la selección
        if (t != Tool.Select) ClearSelection();

        // Se recuerda para el próximo editor, también después de reiniciar (salvo flecha, recortar y
        // borrador: con esas no se empieza, y queda la anterior)
        if (CanStartWith(t) && AppSettings.Current.UltimaHerramienta != t)
        {
            AppSettings.Current.UltimaHerramienta = t;
            try { AppSettings.Current.Save(); } catch { /* se aplica igual en esta sesión */ }
        }

        _ink.EditingMode = EditingModeFor(t);
        _ink.UseCustomCursor = true;
        _ink.Cursor = ToolCursor;

        RefreshSwatches();
        UpdateDrawingAttributes();
        UpdatePointer();
    }

    /// <summary>
    /// Si una captura puede empezar a trabajarse con <paramref name="t"/>. Flecha, Recortar y
    /// Borrador no: aunque hayan sido las últimas, se empieza con la que se usó antes.
    /// </summary>
    static bool CanStartWith(Tool t) => t is not (Tool.Arrow or Tool.Crop or Tool.Eraser);

    static InkCanvasEditingMode EditingModeFor(Tool t) => t switch
    {
        Tool.Pen or Tool.Highlighter => InkCanvasEditingMode.Ink,
        Tool.Eraser => InkCanvasEditingMode.EraseByStroke,
        _ => InkCanvasEditingMode.None,
    };

    // El puntero del sistema se oculta: lo reemplaza el de EditorView.Pointer.cs.
    // Seleccionar y Recortar usan los del sistema (Recortar los cambia según el borde).
    Cursor ToolCursor => _tool is Tool.Select or Tool.Crop ? Cursors.Arrow : Cursors.None;

    /// <param name="applyToSelection">Si hay trazos seleccionados, también se pintan (no en la rotación automática).</param>
    void SetColor(Color color, bool applyToSelection = true)
    {
        CurrentColor = color;
        RefreshSwatches();
        UpdateDrawingAttributes();
        if (_editing != null) _editing.Foreground = new SolidColorBrush(color);
        if (applyToSelection) ApplyColorToSelection(color);
        UpdatePointer();
    }

    // Rotación después de cada trazo, en el orden de las muestras de la barra (el de Palette),
    // sin negro ni blanco en el lápiz. El resaltador rota aparte.
    // Rojo → amarillo → verde → azul → morado → naranja; amarillo → verde → azul.
    static readonly Color[] PenRotation = { Palette[0].color, Palette[1].color, Palette[2].color, Palette[3].color, Palette[4].color, Palette[5].color };
    static readonly Color[] HighlightRotation = { Palette[1].color, Palette[2].color, Palette[3].color };

    /// <summary>
    /// Después de agregar un trazo, el color pasa al siguiente de la rotación (si está activado
    /// en Ajustes). No toca el trazo recién hecho aunque siga seleccionado. Devuelve el paso de
    /// deshacer del cambio de color (null si no rota), para registrarlo junto con el trazo:
    /// deshacer el trazo vuelve al color con el que se hizo y rehacerlo vuelve a rotar.
    /// </summary>
    IUndo AdvanceColor()
    {
        if (!AppSettings.Current.RotarColores) return null;
        bool highlight = _tool == Tool.Highlighter;
        var rotation = highlight ? HighlightRotation : PenRotation;
        var before = CurrentColor;
        var after = ColorRotation.Next(before, rotation); // uno fuera de la rotación (negro, blanco) → el primero
        SetColor(after, applyToSelection: false);
        return new ActionChange(
            () => SwapRotatedColor(highlight, after, before),
            () => SwapRotatedColor(highlight, before, after));
    }

    /// <summary>
    /// Al cargar una captura con trazos o textos: cada familia sigue con el color que tocaría
    /// después de lo último dibujado (repite la rotación en orden de creación), en lugar de
    /// empezar por el rojo. Devuelve qué familias tenían algo: esas no toman el color de la
    /// pestaña anterior cuando se elige por primera vez.
    /// </summary>
    (bool pen, bool highlight) ResumeColors()
    {
        var pen = new List<(long order, ColorStep step, Color color)>();
        var highlight = new List<(long order, ColorStep step, Color color)>();
        foreach (var s in _ink.Strokes)
        {
            if (s.StylusPoints.Count == 0) continue;
            var c = s.DrawingAttributes.Color;
            if (s.DrawingAttributes.IsHighlighter) highlight.Add((OrderOf(s), ColorStep.Stroke, c));
            else pen.Add((OrderOf(s), IsTiedArrow(s) ? ColorStep.TiedArrow : ColorStep.Stroke, c));
        }
        foreach (var tb in TextBlocks)
            if (tb.Foreground is SolidColorBrush b) pen.Add((tb.Tag is long o ? o : 0, ColorStep.Text, b.Color));
        bool rotate = AppSettings.Current.RotarColores;
        if (pen.Count > 0)
            _penColor = ColorRotation.Resume(_penColor, pen.OrderBy(e => e.order).Select(e => (e.step, e.color)), PenRotation, rotate);
        if (highlight.Count > 0)
            _highlightColor = ColorRotation.Resume(_highlightColor, highlight.OrderBy(e => e.order).Select(e => (e.step, e.color)), HighlightRotation, rotate);
        return (pen.Count > 0, highlight.Count > 0);
    }

    /// <summary>
    /// Pasa el color de una familia (lápiz/formas/texto o resaltador) de <paramref name="from"/> a
    /// <paramref name="to"/>, solo si sigue siendo <paramref name="from"/>: si entretanto se eligió
    /// otro a mano, deshacer el trazo no se lo pisa.
    /// </summary>
    void SwapRotatedColor(bool highlight, Color from, Color to)
    {
        if ((highlight ? _highlightColor : _penColor) != from) return;
        if (highlight == (_tool == Tool.Highlighter)) SetColor(to, applyToSelection: false);
        else if (highlight) _highlightColor = to;
        else _penColor = to;
    }

    void SetSize(double size)
    {
        _size = Math.Clamp(size, 1, 20);
        RefreshSizes();
        UpdateDrawingAttributes();
        if (_editing != null) _editing.FontSize = FontSizeFor(_size);
        ApplySizeToSelection(_size);
        UpdatePointer();
    }

    void RefreshSwatches()
    {
        var current = CurrentColor;
        foreach (var (b, c) in _swatches) b.IsChecked = c == current;
        RefreshPlacePickers();
    }

    void RefreshSizes()
    {
        foreach (var (b, s) in _sizeButtons) b.IsChecked = s == _size;
        _sizeText.Text = T.Actual.EditorPx(_size);
        RefreshPlacePickers();
    }

    DrawingAttributes MakeAttributes()
    {
        bool hl = _tool == Tool.Highlighter;
        return new DrawingAttributes
        {
            Color = CurrentColor,
            Width = hl ? Math.Max(4, _size * 1.5) : _size,
            Height = hl ? Math.Max(14, _size * 4) : _size,
            IsHighlighter = hl,
            StylusTip = hl ? StylusTip.Rectangle : StylusTip.Ellipse,
            FitToCurve = _tool is Tool.Pen or Tool.Highlighter,
            IgnorePressure = true,
        };
    }

    void UpdateDrawingAttributes() => _ink.DefaultDrawingAttributes = MakeAttributes();

    static double FontSizeFor(double size) => Math.Max(14, size * 5);
}
