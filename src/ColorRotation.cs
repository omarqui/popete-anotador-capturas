// ----------------------------------------------------------------------------
//  Rotación de colores
//
//  Después de cada trazo el color pasa al siguiente de la rotación (si está
//  activada en Ajustes). Al retomar una captura con trazos, el editor repite la
//  rotación sobre lo ya dibujado para seguir con el color que tocaría.
// ----------------------------------------------------------------------------

/// <summary>Qué hizo un elemento, al crearse, con el color de su familia (lápiz/formas/texto o resaltador).</summary>
enum ColorStep
{
    /// <summary>Un trazo con el color actual: después, la rotación pasa al siguiente.</summary>
    Stroke,
    /// <summary>Un texto con el color actual: el color no rota.</summary>
    Text,
    /// <summary>Una flecha que sale de otro trazo: toma su color sin cambiar el actual, pero rota igual.</summary>
    TiedArrow,
}

/// <summary>
/// La rotación de colores, sin controles de por medio (con tests). Al retomar una captura,
/// <see cref="Resume"/> repite la rotación sobre lo ya dibujado para seguir con el color que
/// tocaría, en lugar de volver al primero.
/// </summary>
static class ColorRotation
{
    /// <summary>
    /// El color que sigue a <paramref name="current"/>; si no está en la rotación (negro, blanco),
    /// el primero. Compara sin el alfa.
    /// </summary>
    public static Color Next(Color current, IReadOnlyList<Color> rotation)
    {
        int i = -1;
        for (int k = 0; k < rotation.Count; k++)
            if (SameRgb(rotation[k], current)) { i = k; break; }
        return rotation[(i + 1) % rotation.Count];
    }

    /// <summary>
    /// El color con el que seguir después de <paramref name="elements"/> (en orden de creación, con
    /// el color que tienen ahora), empezando por <paramref name="start"/>. Sin rotación, el de lo
    /// último dibujado.
    /// </summary>
    public static Color Resume(Color start, IEnumerable<(ColorStep step, Color color)> elements,
        IReadOnlyList<Color> rotation, bool rotate)
    {
        var current = start;
        foreach (var (step, color) in elements)
            current = step switch
            {
                ColorStep.Stroke => rotate ? Next(color, rotation) : color,
                ColorStep.Text => color,
                _ => rotate ? Next(current, rotation) : current,
            };
        return current;
    }

    static bool SameRgb(Color a, Color b) => a.R == b.R && a.G == b.G && a.B == b.B;
}
