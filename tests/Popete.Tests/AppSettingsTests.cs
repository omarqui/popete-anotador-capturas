// Ajustes guardados de versiones anteriores (src/AppSettings.cs).
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

public class AppSettingsTests
{
    static readonly JsonSerializerOptions Options = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };

    static AppSettings Read(string json) => JsonSerializer.Deserialize<AppSettings>(json, Options);

    [Fact]
    public void De_fabrica_se_trabaja_en_el_lugar()
        => Assert.Equal(ModoTrabajo.EnElLugar, Read("{}").ModoTrabajo);

    [Fact]
    public void El_modo_que_guardo_la_1_3_0_se_ignora()
        => Assert.Equal(ModoTrabajo.EnElLugar, Read("{\"ModoTrabajo\":\"Pestanas\"}").ModoTrabajo);

    [Fact]
    public void Las_pestanas_elegidas_desde_la_1_3_1_se_respetan()
    {
        var s = Read("{\"ModoDeTrabajo\":\"Pestanas\"}");
        Assert.Equal(ModoTrabajo.Pestanas, s.ModoTrabajo);
        Assert.Contains("\"ModoDeTrabajo\"", JsonSerializer.Serialize(s, Options));
    }

    [Fact]
    public void Sin_EncabezadoIdeas_en_el_archivo_es_null()
        => Assert.Null(Read("{}").EncabezadoIdeas);

    [Fact]
    public void Sin_Idioma_en_el_archivo_es_null()
        => Assert.Null(Read("{}").Idioma);

    [Fact]
    public void Sin_CapturasDeOtras_en_el_archivo_es_false()
    {
        Assert.False(Read("{}").CapturasDeOtras);
        Assert.False(Read("{\"ModoDeTrabajo\":\"Pestanas\"}").CapturasDeOtras); // también para quien ya usaba Popete
    }

    [Fact]
    public void CapturasDeOtras_guardado_se_lee()
        => Assert.True(Read("{\"CapturasDeOtras\":true}").CapturasDeOtras);

    [Fact]
    public void El_Idioma_guardado_se_lee()
        => Assert.Equal(ModoIdioma.Ingles, Read("{\"Idioma\":\"Ingles\"}").Idioma);
}
