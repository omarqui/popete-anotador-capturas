// ----------------------------------------------------------------------------
//  Ventana de historial
// ----------------------------------------------------------------------------
sealed class HistoryWindow : Window
{
    readonly Action<Session> _open;
    readonly WrapPanel _panel = new WrapPanel { Margin = new Thickness(10) };
    readonly TextBlock _count = new TextBlock
    {
        VerticalAlignment = VerticalAlignment.Center,
        FontWeight = FontWeights.SemiBold,
        FontSize = 14,
    };

    public HistoryWindow(Action<Session> open)
    {
        _open = open;
        Title = T.Actual.HistorialTitulo(AppInfo.Name);
        Width = 980;
        Height = 640;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Theme.Attach(this);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        var refresh = Ui.Btn(T.Actual.HistorialActualizar, T.Actual.HistorialActualizarTip, Refresh, Icons.Refresh);
        refresh.Margin = new Thickness(0, 0, 8, 0);
        buttons.Children.Add(refresh);
        buttons.Children.Add(Ui.Btn(T.Actual.HistorialAbrirCarpeta, T.Actual.HistorialAbrirCarpetaTip, () =>
        {
            History.EnsureRoot();
            Process.Start("explorer.exe", $"\"{History.Root}\"");
        }, Icons.Folder));

        var top = new DockPanel { Margin = new Thickness(16, 10, 12, 10) };
        DockPanel.SetDock(buttons, Dock.Right);
        top.Children.Add(buttons);
        top.Children.Add(_count);

        var root = new DockPanel();
        var topBorder = new Border
        {
            Child = top,
            BorderThickness = new Thickness(0, 0, 0, 1),
        };
        topBorder.SetResourceReference(Border.BorderBrushProperty, "Borde");
        DockPanel.SetDock(topBorder, Dock.Top);
        root.Children.Add(topBorder);
        root.Children.Add(new ScrollViewer { Content = _panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        Content = root;

        // Se recarga cada vez que la ventana vuelve al frente
        Activated += (s, e) => Refresh();

        // Soltar imágenes sobre el historial: cada una se abre en un editor nuevo
        AllowDrop = true;
        PreviewDragOver += (s, e) =>
        {
            e.Effects = CaptureHost.HasImages(e.Data) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        };
        PreviewDrop += (s, e) =>
        {
            if (!CaptureHost.HasImages(e.Data)) return;
            e.Handled = true;
            CaptureHost.OpenDropped(e.Data, null);
            Refresh();
        };
    }

    void Refresh()
    {
        _panel.Children.Clear();
        var sessions = History.List();
        _count.Text = T.Actual.HistorialContador(sessions.Count);

        if (sessions.Count == 0)
        {
            var empty = new TextBlock
            {
                Text = T.Actual.HistorialVacio,
                Margin = new Thickness(10),
            };
            empty.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
            _panel.Children.Add(empty);
            return;
        }
        foreach (var s in sessions) _panel.Children.Add(Card(s));
    }

    Border Card(Session s)
    {
        var thumb = new Image { Height = 150, Stretch = Stretch.Uniform, Margin = new Thickness(0, 0, 0, 6) };
        try { if (File.Exists(s.ThumbPath)) thumb.Source = History.LoadImage(s.ThumbPath); } catch { }

        bool abierta = EditorShell.IsOpen(s.Meta.Id);
        var info = new TextBlock
        {
            Text = T.Actual.HistorialFila(s.Meta.Updated, s.Meta.Width, s.Meta.Height, abierta),
            FontSize = 12,
        };
        info.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");

        var bar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
        var resume = Ui.Btn(T.Actual.HistorialRetomar, T.Actual.HistorialRetomarTip, () => _open(s), Icons.Pen, "EstiloPrimario");
        resume.Margin = new Thickness(0, 0, 8, 0);
        bar.Children.Add(resume);
        bar.Children.Add(Ui.Btn(T.Actual.HistorialEliminar, T.Actual.HistorialEliminarTip, () => Delete(s), Icons.Trash));

        var stack = new StackPanel();
        stack.Children.Add(thumb);
        stack.Children.Add(info);
        stack.Children.Add(bar);

        var card = new Border
        {
            Width = 270,
            Margin = new Thickness(6),
            Padding = new Thickness(10),
            CornerRadius = new CornerRadius(8),
            BorderThickness = new Thickness(1),
            Child = stack,
            Cursor = Cursors.Hand,
            ToolTip = T.Actual.HistorialDobleClic,
        };
        card.SetResourceReference(Border.BackgroundProperty, "Superficie");
        card.SetResourceReference(Border.BorderBrushProperty, "Borde");
        card.MouseLeftButtonDown += (o, e) => { if (e.ClickCount == 2) _open(s); };
        return card;
    }

    void Delete(Session s)
    {
        if (EditorShell.IsOpen(s.Meta.Id))
        {
            ConfirmDialog.Inform(this, T.Actual.HistorialAbiertaTitulo,
                T.Actual.HistorialAbiertaTexto);
            _open(s); // lleva a su pestaña
            return;
        }
        if (!ConfirmDialog.Ask(this, T.Actual.HistorialEliminarTitulo,
                T.Actual.HistorialEliminarTexto, T.Actual.HistorialEliminar))
            return;
        try { History.Delete(s); }
        catch (Exception ex) { ConfirmDialog.Inform(this, T.Actual.HistorialNoSePudoEliminar, ex.Message); }
        Refresh();
    }
}
