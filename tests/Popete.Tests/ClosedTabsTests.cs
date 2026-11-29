// Pila de pestañas cerradas en la sesión (src/ClosedTabs.cs), para Ctrl+Shift+T.
using Xunit;

public class ClosedTabsTests
{
    [Fact]
    public void Reabre_en_orden_inverso()
    {
        var c = new ClosedTabs();
        c.Push("a");
        c.Push("b");
        Assert.True(c.Any);
        Assert.Equal("b", c.Pop(_ => true));
        Assert.Equal("a", c.Pop(_ => true));
        Assert.False(c.Any);
    }

    [Fact]
    public void Saltea_las_que_no_se_pueden_abrir()
    {
        var c = new ClosedTabs();
        c.Push("a");
        c.Push("borrada");
        c.Push("abierta");
        Assert.Equal("a", c.Pop(id => id == "a"));
        Assert.False(c.Any); // las salteadas no vuelven
    }

    [Fact]
    public void Vacia_da_null()
        => Assert.Null(new ClosedTabs().Pop(_ => true));

    [Fact]
    public void Cerrar_otra_vez_la_misma_no_la_duplica()
    {
        var c = new ClosedTabs();
        c.Push("a");
        c.Push("b");
        c.Push("a"); // se reabrió y se volvió a cerrar: queda arriba una sola vez
        Assert.Equal("a", c.Pop(_ => true));
        Assert.Equal("b", c.Pop(_ => true));
        Assert.Null(c.Pop(_ => true));
    }
}
