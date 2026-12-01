// Rotación de colores y el color con el que se sigue al retomar una captura (src/ColorRotation.cs).
using System.Windows.Media;
using Xunit;

public class ColorRotationTests
{
    static readonly Color Rojo = Color.FromRgb(232, 17, 35);
    static readonly Color Amarillo = Color.FromRgb(255, 214, 0);
    static readonly Color Verde = Color.FromRgb(0, 168, 80);
    static readonly Color Azul = Color.FromRgb(0, 120, 215);
    static readonly Color[] Rotacion = { Rojo, Amarillo, Verde, Azul };

    [Fact]
    public void Next_pasa_al_siguiente_y_vuelve_al_primero()
    {
        Assert.Equal(Amarillo, ColorRotation.Next(Rojo, Rotacion));
        Assert.Equal(Rojo, ColorRotation.Next(Azul, Rotacion));
    }

    [Fact]
    public void Next_fuera_de_la_rotacion_da_el_primero()
    {
        Assert.Equal(Rojo, ColorRotation.Next(Colors.Black, Rotacion));
    }

    [Fact]
    public void Next_ignora_el_alfa()
    {
        Assert.Equal(Verde, ColorRotation.Next(Color.FromArgb(128, 255, 214, 0), Rotacion));
    }

    [Fact]
    public void Sin_elementos_queda_el_inicial()
    {
        Assert.Equal(Rojo, ColorRotation.Resume(Rojo, new (ColorStep, Color)[0], Rotacion, rotate: true));
    }

    [Fact]
    public void Sigue_al_color_del_ultimo_trazo()
    {
        var hechos = new[] { (ColorStep.Stroke, Rojo), (ColorStep.Stroke, Amarillo) };
        Assert.Equal(Verde, ColorRotation.Resume(Rojo, hechos, Rotacion, rotate: true));
    }

    [Fact]
    public void Un_texto_deja_su_color_sin_rotar()
    {
        var hechos = new[] { (ColorStep.Stroke, Rojo), (ColorStep.Text, Amarillo) };
        Assert.Equal(Amarillo, ColorRotation.Resume(Rojo, hechos, Rotacion, rotate: true));
    }

    [Fact]
    public void La_flecha_unida_rota_desde_el_actual_y_no_desde_su_color()
    {
        // Rojo → (amarillo) flecha unida roja, del trazo de origen → verde
        var hechos = new[] { (ColorStep.Stroke, Rojo), (ColorStep.TiedArrow, Rojo) };
        Assert.Equal(Verde, ColorRotation.Resume(Rojo, hechos, Rotacion, rotate: true));
    }

    [Fact]
    public void Un_trazo_recoloreado_a_mano_cuenta_con_su_color_de_ahora()
    {
        var hechos = new[] { (ColorStep.Stroke, Azul) };
        Assert.Equal(Rojo, ColorRotation.Resume(Rojo, hechos, Rotacion, rotate: true));
    }

    [Fact]
    public void Sin_rotacion_sigue_con_el_color_del_ultimo()
    {
        var hechos = new[] { (ColorStep.Stroke, Verde), (ColorStep.TiedArrow, Verde) };
        Assert.Equal(Verde, ColorRotation.Resume(Rojo, hechos, Rotacion, rotate: false));
    }
}
