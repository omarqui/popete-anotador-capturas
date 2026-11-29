// ----------------------------------------------------------------------------
//  El lienzo de la pestaña nueva (el «+» o Ctrl+N del editor)
//
//  Una pestaña sin captura, desde la que llega una: tomar una captura, abrir un
//  archivo, pegar del portapapeles o soltar una imagen. Lo que llega ocupa esta
//  misma pestaña (EditorShell.OpenIncoming). No se guarda ni entra al historial.
// ----------------------------------------------------------------------------
sealed class NewTabView : UserControl
{
    readonly EditorShell _shell;
    readonly StackPanel _panel = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    readonly System.Windows.Shapes.Rectangle _zone = new System.Windows.Shapes.Rectangle
    {
        StrokeThickness = 1.5,
        StrokeDashArray = new DoubleCollection { 4, 3 },
        RadiusX = 12,
        RadiusY = 12,
        IsHitTestVisible = false,
    };
    readonly TextBlock _message = new TextBlock
    {
        FontSize = 12,
        HorizontalAlignment = HorizontalAlignment.Center,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(0, 14, 0, 0),
    };

    public NewTabView(EditorShell shell)
    {
        _shell = shell;
        Focusable = true;
        SetResourceReference(BackgroundProperty, "Lienzo");
        _zone.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, "Borde");
        _message.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");

        var picture = new ContentControl { Content = Ui.Icon(Icons.Capture, 44, 1.5), HorizontalAlignment = HorizontalAlignment.Center, Focusable = false };
        picture.SetResourceReference(ForegroundProperty, "TextoSecundario");
        var hint = new TextBlock { Text = T.Actual.NuevaArrastra, FontSize = 18, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 22) };
        hint.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        _panel.Children.Add(picture);
        _panel.Children.Add(hint);
        _panel.Children.Add(BuildButtons());
        _panel.Children.Add(_message);

        var root = new Grid { Margin = new Thickness(32) };
        root.Children.Add(_zone);
        root.Children.Add(_panel);
        Content = root;
        EnableDrop();
    }

    /// <summary>
    /// «Tomar captura» (con «▾» para el retraso), «Abrir…» y «Pegar del portapapeles», con sus atajos.
    /// La captura ocupa esta pestaña (CaptureTarget.NewTab).
    /// </summary>
    FrameworkElement BuildButtons()
    {
        var t = T.Actual;
        var capture = Ui.Btn(t.NuevaTomarCaptura, null, () => NewCapture.Start(0, CaptureTarget.NewTab), Icons.Capture, "EstiloPrimario");
        var delay = Ui.IconBtn(Icons.ChevronDown, t.NuevaConRetraso, () => { });
        delay.SetResourceReference(StyleProperty, "EstiloPrimario");
        delay.Content = Ui.Icon(Icons.ChevronDown, 14, 2);
        delay.Margin = new Thickness(2, 0, 0, 0);
        delay.Padding = new Thickness(6, 0, 6, 0);
        var menu = new ContextMenu { PlacementTarget = delay, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
        foreach (int seconds in CaptureHost.CaptureDelays)
        {
            int n = seconds;
            var item = new MenuItem { Header = t.RetrasoSegundos(n) };
            item.Click += (s, e) => NewCapture.StartAfterMenu(n, CaptureTarget.NewTab);
            menu.Items.Add(item);
        }
        delay.Click += (s, e) => menu.IsOpen = true;

        var open = Ui.Btn(null, null, () => _shell.OpenImageFiles());
        open.Content = LabelWithKey(t.NuevaAbrir, Icons.Folder, "Ctrl+O");
        var paste = Ui.Btn(null, null, () => _shell.PasteImage());
        paste.Content = LabelWithKey(t.NuevaPegar, Icons.Copy, "Ctrl+V");

        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        row.Children.Add(capture);
        row.Children.Add(delay);
        open.Margin = new Thickness(12, 0, 0, 0);
        row.Children.Add(open);
        paste.Margin = new Thickness(8, 0, 0, 0);
        row.Children.Add(paste);
        return row;
    }

    /// <summary>Ícono, texto y la tecla del atajo dibujada.</summary>
    static object LabelWithKey(string text, string icon, string key)
    {
        var p = new StackPanel { Orientation = Orientation.Horizontal };
        p.Children.Add(Ui.Icon(icon, 16));
        p.Children.Add(new TextBlock { Text = text, Margin = new Thickness(6, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center });
        p.Children.Add(Ui.Keycap(key));
        return p;
    }

    /// <summary>Soltar una imagen (archivo o imagen de otra app): ocupa esta pestaña; mientras se arrastra, la zona se resalta.</summary>
    void EnableDrop()
    {
        AllowDrop = true;
        PreviewDragOver += (s, e) =>
        {
            e.Handled = true;
            if (!CaptureHost.HasImages(e.Data))
            {
                e.Effects = DragDropEffects.None; // un archivo que no es imagen: el cursor lo dice
                return;
            }
            e.Effects = DragDropEffects.Copy;
            _zone.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, "Acento");
            e.Handled = true;
        };
        PreviewDragLeave += (s, e) => _zone.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, "Borde");
        PreviewDrop += (s, e) =>
        {
            _zone.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, "Borde");
            if (!CaptureHost.HasImages(e.Data)) return;
            e.Handled = true;
            if (_shell.OpenImagesInNewTab(CaptureHost.ImagesFrom(e.Data)) == 0) ShowMessage(T.Actual.EditorNoSePudoAbrirImagen);
        };
    }

    /// <summary>Pasó al frente: toma el foco para que le lleguen Ctrl+V y Ctrl+O.</summary>
    public void OnSelected() => Dispatcher.InvokeAsync(() => Focus(), DispatcherPriority.Input);

    /// <summary>Un aviso debajo de los botones (por ejemplo, el portapapeles sin imagen).</summary>
    public void ShowMessage(string text) => _message.Text = text;
}
