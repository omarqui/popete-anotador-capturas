// A qué ventana se le puede devolver el foco al cancelar una captura (src/ForegroundTarget.cs).
using Xunit;

public class ForegroundTargetTests
{
    [Fact]
    public void Una_ventana_de_otro_programa_sirve()
        => Assert.True(ForegroundTarget.IsUsable("Chrome_WidgetWin_1", ownProcess: false, visible: true));

    [Theory]
    [InlineData("Shell_TrayWnd")]
    [InlineData("Shell_SecondaryTrayWnd")]
    [InlineData("TopLevelWindowForOverflowXamlIsland")]
    [InlineData("NotifyIconOverflowWindow")]
    public void La_barra_de_tareas_y_los_iconos_ocultos_no(string cls)
        => Assert.False(ForegroundTarget.IsUsable(cls, ownProcess: false, visible: true));

    [Fact]
    public void Una_ventana_oculta_de_Popete_no()
        // la del NotifyIcon, al frente mientras se ve el menú de la bandeja
        => Assert.False(ForegroundTarget.IsUsable("WindowsForms10.Window.8.app.0.1", ownProcess: true, visible: false));

    [Fact]
    public void Una_ventana_visible_de_Popete_sirve()
        => Assert.True(ForegroundTarget.IsUsable("HwndWrapper[Popete;;1]", ownProcess: true, visible: true));
}
