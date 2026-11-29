// ----------------------------------------------------------------------------
//  Adónde va cada imagen que llega (abrir, pegar o soltar), con tests
//
//  Desde la pestaña nueva o desde una captura sin anotaciones, la primera imagen
//  que no está abierta ocupa esa pestaña y las demás van pegadas a su derecha.
//  Desde una captura con anotaciones, todas van al lado (nunca se pisa lo
//  dibujado). Una imagen que ya está abierta en otra pestaña la elige.
// ----------------------------------------------------------------------------
enum IncomingOrigin { None, NewTab, EmptyCapture, AnnotatedCapture }

enum IncomingAction { FillOrigin, InsertAfter, SelectExisting }

static class IncomingImages
{
    /// <param name="alreadyOpen">Por imagen: si ya está abierta en otra pestaña.</param>
    /// <returns>Qué hacer con cada imagen, en el mismo orden. Sin origen, InsertAfter es «al final».</returns>
    public static IncomingAction[] Plan(IncomingOrigin origin, bool[] alreadyOpen)
    {
        bool free = origin is IncomingOrigin.NewTab or IncomingOrigin.EmptyCapture;
        var plan = new IncomingAction[alreadyOpen.Length];
        for (int i = 0; i < plan.Length; i++)
        {
            if (alreadyOpen[i]) plan[i] = IncomingAction.SelectExisting;
            else if (free)
            {
                plan[i] = IncomingAction.FillOrigin;
                free = false;
            }
            else plan[i] = IncomingAction.InsertAfter;
        }
        return plan;
    }
}
