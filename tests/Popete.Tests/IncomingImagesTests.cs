// Adónde va cada imagen que llega: abrir, pegar o soltar (src/IncomingImages.cs).
using Xunit;
using static IncomingAction;

public class IncomingImagesTests
{
    [Fact]
    public void Lienzo_una_imagen_lo_ocupa()
        => Assert.Equal(new[] { FillOrigin }, IncomingImages.Plan(IncomingOrigin.NewTab, new[] { false }));

    [Fact]
    public void Lienzo_varias_la_primera_lo_ocupa()
        => Assert.Equal(new[] { FillOrigin, InsertAfter, InsertAfter },
            IncomingImages.Plan(IncomingOrigin.NewTab, new[] { false, false, false }));

    [Fact]
    public void Captura_vacia_igual_que_el_lienzo()
        => Assert.Equal(new[] { FillOrigin, InsertAfter }, IncomingImages.Plan(IncomingOrigin.EmptyCapture, new[] { false, false }));

    [Fact]
    public void Con_anotaciones_todas_al_lado()
        => Assert.Equal(new[] { InsertAfter, InsertAfter }, IncomingImages.Plan(IncomingOrigin.AnnotatedCapture, new[] { false, false }));

    [Fact]
    public void Ya_abierta_se_elige_y_el_lienzo_sigue_libre()
        => Assert.Equal(new[] { SelectExisting, FillOrigin }, IncomingImages.Plan(IncomingOrigin.NewTab, new[] { true, false }));

    [Fact]
    public void Sin_origen_todas_al_final()
        => Assert.Equal(new[] { InsertAfter }, IncomingImages.Plan(IncomingOrigin.None, new[] { false }));
}
