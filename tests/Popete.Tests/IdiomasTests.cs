// Idioma de la interfaz (src/Idiomas.cs, src/Textos.cs).
using Xunit;

public class IdiomasTests
{
    [Theory] [InlineData("es-ES")] [InlineData("es-MX")] [InlineData("es-419")] [InlineData("es")]
    public void Como_Windows_en_espanol_es_es(string c) => Assert.Equal("es", Idiomas.Resolver(ModoIdioma.Sistema, c));

    [Theory] [InlineData("en-US")] [InlineData("pt-BR")] [InlineData("fr-FR")] [InlineData("")] [InlineData(null)]
    public void Como_Windows_en_otro_idioma_es_en(string c) => Assert.Equal("en", Idiomas.Resolver(ModoIdioma.Sistema, c));

    [Fact]
    public void Forzados_ignoran_Windows()
    {
        Assert.Equal("es", Idiomas.Resolver(ModoIdioma.Espanol, "en-US"));
        Assert.Equal("en", Idiomas.Resolver(ModoIdioma.Ingles, "es-ES"));
    }

    [Fact]
    public void Usuario_actual_sin_Idioma_queda_en_espanol() => Assert.Equal(ModoIdioma.Espanol, Idiomas.Inicial(true, null));

    [Fact]
    public void Instalacion_nueva_sigue_a_Windows() => Assert.Equal(ModoIdioma.Sistema, Idiomas.Inicial(false, null));

    [Theory] [InlineData(true)] [InlineData(false)]
    public void Lo_guardado_se_respeta(bool habia) => Assert.Equal(ModoIdioma.Ingles, Idiomas.Inicial(habia, ModoIdioma.Ingles));

    [Fact]
    public void T_arranca_en_espanol_y_cambia()
    {
        T.Fijar("en");
        Assert.Equal("en", T.Actual.Lang);
        Assert.Equal("en", T.Cultura.Name);
        T.Fijar("es");
        Assert.Equal("es", T.Actual.Lang);
    }
}
