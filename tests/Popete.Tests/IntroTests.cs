// Cuándo se muestra la intro del primer uso (src/Intro.cs).
using Xunit;

public class IntroTests
{
    [Fact]
    public void Instalacion_nueva_la_muestra()
    {
        var (mostrar, vista) = Intro.Decidir(false, null, null);
        Assert.True(mostrar);
        Assert.Null(vista);
    }

    [Fact]
    public void Usuario_actual_sin_IntroVista_la_ve_en_lugar_de_las_novedades()
    {
        var (mostrar, vista) = Intro.Decidir(false, "1.5.0", "1.4.2");
        Assert.True(mostrar);
        Assert.Equal("1.5.0", vista);
    }

    [Fact]
    public void Ya_vista_no_se_muestra_y_la_version_queda()
    {
        var (mostrar, vista) = Intro.Decidir(true, "1.5.0", "1.4.2");
        Assert.False(mostrar);
        Assert.Equal("1.4.2", vista);
    }

    [Fact]
    public void Sin_paquete_se_muestra_y_la_version_queda()
    {
        var (mostrar, vista) = Intro.Decidir(false, null, "1.4.2");
        Assert.True(mostrar);
        Assert.Equal("1.4.2", vista);
    }
}
