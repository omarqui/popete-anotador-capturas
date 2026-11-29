// ----------------------------------------------------------------------------
//  Pestañas cerradas en la sesión, para reabrirlas con Ctrl+Shift+T (issue #1)
//
//  Una pila de ids de capturas: la última cerrada arriba. Al reabrir se saltean
//  (y se descartan) las que ya no se pueden abrir: borradas del historial o ya
//  abiertas otra vez. Cerrar de nuevo una que ya estaba en la pila la sube, sin
//  duplicarla. Vive mientras Popete esté abierto; no se guarda.
// ----------------------------------------------------------------------------
sealed class ClosedTabs
{
    readonly List<string> _ids = new List<string>(); // la última cerrada, al final

    public bool Any => _ids.Count > 0;

    public void Push(string id)
    {
        _ids.Remove(id);
        _ids.Add(id);
    }

    /// <summary>La última cerrada que se pueda abrir (<paramref name="usable"/>), o null si no queda ninguna.</summary>
    public string Pop(Func<string, bool> usable)
    {
        while (_ids.Count > 0)
        {
            string id = _ids[^1];
            _ids.RemoveAt(_ids.Count - 1);
            if (usable(id)) return id;
        }
        return null;
    }
}
