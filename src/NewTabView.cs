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

        var hint = new TextBlock { Text = T.Actual.NuevaArrastra, FontSize = 18, HorizontalAlignment = HorizontalAlignment.Center };
        hint.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        _panel.Children.Add(hint);
        _panel.Children.Add(_message);

        var root = new Grid { Margin = new Thickness(32) };
        root.Children.Add(_zone);
        root.Children.Add(_panel);
        Content = root;
        EnableDrop();
    }

    /// <summary>Soltar una imagen (archivo o imagen de otra app): ocupa esta pestaña; mientras se arrastra, la zona se resalta.</summary>
    void EnableDrop()
    {
        AllowDrop = true;
        PreviewDragOver += (s, e) =>
        {
            if (!CaptureHost.HasImages(e.Data)) return;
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
