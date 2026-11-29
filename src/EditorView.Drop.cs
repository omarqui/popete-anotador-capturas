// ----------------------------------------------------------------------------
//  Editor — soltar imágenes
//
//  Se puede arrastrar una imagen (archivo del Explorador o imagen de otra app)
//  sobre el editor. Si esta pestaña todavía no tiene anotaciones, la imagen la
//  reemplaza en el mismo lugar; si ya tiene algo, se abre en otra pestaña al
//  lado (EditorShell.OpenImages). La captura reemplazada queda en el historial.
// ----------------------------------------------------------------------------
sealed partial class EditorView
{
    /// <summary>Sin trazos, textos ni recorte: se puede reusar la pestaña para otra imagen.</summary>
    public bool IsEmpty => _ink.Strokes.Count == 0 && !TextBlocks.Any() && !IsCropped;

    void EnableDrop()
    {
        AllowDrop = true;
        // Preview: el editor decide antes que el cuadro de texto o la tinta
        PreviewDragOver += (s, e) =>
        {
            if (!CaptureHost.HasImages(e.Data)) return;
            e.Effects = DragDropEffects.Copy;
            _status.Text = IsEmpty ? T.Actual.EditorSueltaAqui : T.Actual.EditorSueltaPestana;
            e.Handled = true;
        };
        PreviewDragLeave += (s, e) => _status.Text = "";
        PreviewDrop += (s, e) =>
        {
            if (!CaptureHost.HasImages(e.Data)) return;
            e.Handled = true;
            _status.Text = "";
            CommitText();
            if (CaptureHost.OpenDropped(e.Data, this) == 0)
                _status.Text = T.Actual.EditorNoSePudoAbrirImagen;
        };
    }

    /// <summary>Un aviso en la barra de estado (por ejemplo, el portapapeles sin imagen al pegar).</summary>
    public void ShowStatus(string text) => _status.Text = text;
}
