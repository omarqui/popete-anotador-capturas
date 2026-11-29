// ----------------------------------------------------------------------------
//  Ventana del editor — imágenes que llegan: abrir (Ctrl+O), pegar (Ctrl+V) y soltar
//
//  Un solo camino para los tres (y para la captura pedida desde la pestaña
//  nueva). Cada imagen pasa al historial (o reabre su captura, si su huella ya
//  está) e IncomingImages decide: ocupa la pestaña de origen (la nueva, o una
//  captura sin anotaciones), va pegada a su derecha, o elige la pestaña que ya
//  la tiene. Una pestaña con anotaciones nunca se reemplaza.
// ----------------------------------------------------------------------------
sealed partial class EditorShell
{
    static string _lastOpenFolder; // la carpeta del último «Abrir…» de la sesión

    /// <summary>
    /// Abre <paramref name="images"/> desde <paramref name="from"/> (el editor donde se soltaron; null o
    /// el de la captura en el lugar: en pestañas al final). Devuelve cuántas abrió.
    /// </summary>
    public static int OpenImages(IReadOnlyList<BitmapSource> images, EditorView from)
    {
        if (images.Count == 0) return 0;
        var shell = _current;
        var origin = from == null ? null : shell?.TabOf(from); // TabOf(null) daría una pestaña sin editor cargado
        if (origin == null)
        {
            // Sin pestaña de origen (la ventana de historial, la captura en el lugar): cada una al final
            foreach (var s in Sessions(images)) Open(s);
            CaptureHost.PruneHistory();
            return images.Count;
        }
        return shell.OpenIncoming(images, origin);
    }

    /// <summary>Lo que llega a la pestaña nueva (soltar sobre su lienzo).</summary>
    public int OpenImagesInNewTab(IReadOnlyList<BitmapSource> images) =>
        images.Count == 0 ? 0 : OpenIncoming(images, _tabs.FirstOrDefault(t => t.IsNew) ?? _selected);

    /// <summary>La captura tomada desde la pestaña nueva la ocupa; si ya no está, va en una pestaña al final.</summary>
    public static void FillNewTab(Session session)
    {
        var shell = _current;
        var newTab = shell?._tabs.FirstOrDefault(t => t.IsNew);
        if (newTab == null)
        {
            Open(session, autoClose: true);
            return;
        }
        shell.Place(new[] { session }, newTab, autoClose: true);
        shell.BringToFront();
    }

    static List<Session> Sessions(IReadOnlyList<BitmapSource> images) =>
        images.Select(img =>
        {
            var sig = ClipboardHelper.Signature(img);
            return History.FindBySignature(sig) ?? History.Create(img, sig);
        }).ToList();

    int OpenIncoming(IReadOnlyList<BitmapSource> images, Tab origin)
    {
        var sessions = Sessions(images);
        Place(sessions, origin, autoClose: false);
        CaptureHost.PruneHistory();
        return sessions.Count;
    }

    /// <summary>Pone <paramref name="sessions"/> en pestañas según IncomingImages, desde <paramref name="origin"/>.</summary>
    void Place(IReadOnlyList<Session> sessions, Tab origin, bool autoClose)
    {
        var kind = origin.IsNew ? IncomingOrigin.NewTab
            : origin.View?.IsEmpty == true ? IncomingOrigin.EmptyCapture
            : IncomingOrigin.AnnotatedCapture;
        var plan = IncomingImages.Plan(kind, sessions.Select(s => Find(s.Meta.Id) != null).ToArray());
        // Si el origen se ocupa (se va), al cerrar la nueva se vuelve a donde volvía él
        var returnTo = kind == IncomingOrigin.AnnotatedCapture ? origin : origin.ReturnTo;
        int insertAt = _tabs.IndexOf(origin) + 1;
        Tab show = null;
        for (int i = 0; i < sessions.Count; i++)
        {
            var s = sessions[i];
            var existing = Find(s.Meta.Id); // también la que abrió una imagen repetida en esta misma tanda
            if (plan[i] == IncomingAction.SelectExisting || existing != null && plan[i] == IncomingAction.InsertAfter)
            {
                if (existing != null) existing.Engaged = true; // se fue a ella a propósito
                show = existing ?? show;
                continue;
            }
            if (plan[i] == IncomingAction.FillOrigin)
            {
                // Ocupa el lugar de la de origen: la nueva se agrega pegada y la de origen se va sin rastro
                var tab = AddTab(s, _tabs.IndexOf(origin) + 1);
                tab.Engaged = true;
                tab.AutoClose = autoClose;
                tab.ReturnTo = returnTo != null && _tabs.Contains(returnTo) ? returnTo : null;
                if (!Select(tab, byUser: false)) continue;
                CloseTab(origin); // sin apilar: la nueva no es una captura y la vacía quedó en el historial
                insertAt = _tabs.IndexOf(tab) + 1;
                show = tab;
                continue;
            }
            var added = AddTab(s, Math.Min(insertAt++, _tabs.Count));
            added.Engaged = true;
            added.AutoClose = autoClose;
            added.ReturnTo = _selected;
            show ??= added;
        }
        if (show != null && show != _selected) Select(show, byUser: false);
        SaveState();
    }

    // ------------------------------------------------------------------ Ctrl+V y Ctrl+O
    /// <summary>
    /// Ctrl+V: la imagen del portapapeles (o los archivos de imagen copiados en el Explorador). Sin imagen,
    /// un aviso en la pestaña. El portapapeles es de otros programas: nunca se confía en él (nota 33).
    /// </summary>
    public void PasteImage()
    {
        var images = new List<BitmapSource>();
        try
        {
            var data = Clipboard.GetDataObject();
            if (data != null && data.GetDataPresent(DataFormats.FileDrop)) images = CaptureHost.ImagesFrom(data);
        }
        catch { /* ocupado por otro programa: TryGetImage reintenta */ }
        if (images.Count == 0 && ClipboardHelper.TryGetImage() is BitmapSource img) images.Add(img);
        if (images.Count == 0)
        {
            ShowNotice(T.Actual.BandejaSinImagen);
            return;
        }
        OpenIncoming(images, _selected);
    }

    /// <summary>Ctrl+O: el diálogo de abrir de Windows, con selección múltiple.</summary>
    public void OpenImageFiles()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Multiselect = true,
            Filter = T.Actual.NuevaFiltroImagenes + "|" + string.Join(";", CaptureHost.ImageExtensions.Select(e => "*" + e)),
            InitialDirectory = _lastOpenFolder ?? Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
        };
        if (dialog.ShowDialog(this) != true || dialog.FileNames.Length == 0 || _current != this) return;
        _lastOpenFolder = Path.GetDirectoryName(dialog.FileNames[0]);
        var images = new List<BitmapSource>();
        foreach (var file in dialog.FileNames)
        {
            try { images.Add(History.LoadImage(file)); }
            catch { /* no es una imagen que Windows sepa abrir */ }
        }
        if (images.Count == 0)
        {
            ShowNotice(T.Actual.EditorNoSePudoAbrirImagen);
            return;
        }
        OpenIncoming(images, _selected);
    }

    /// <summary>Un aviso en la pestaña elegida: debajo de los botones del lienzo, o en la barra de estado del editor.</summary>
    void ShowNotice(string text)
    {
        if (_selected?.IsNew == true) _selected.NewView?.ShowMessage(text);
        else _selected?.View?.ShowStatus(text);
    }
}
