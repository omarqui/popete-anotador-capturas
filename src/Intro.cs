// ----------------------------------------------------------------------------
//  Intro del primer uso: la decisión de mostrarla, sin WPF (con tests).
//  La ventana es IntroWindow.
// ----------------------------------------------------------------------------
static class Intro
{
    /// <summary>
    /// Si se muestra la intro al arrancar y qué versión queda como vista para las novedades.
    /// Se muestra mientras no se haya visto. Si se muestra y hay paquete (<paramref name="instalada"/>
    /// no es null), la intro reemplaza a las novedades de esta versión: la vista pasa a ser la
    /// instalada. Si no, queda <paramref name="ultimaVista"/>.
    /// </summary>
    public static (bool Mostrar, string UltimaVersionVista) Decidir(bool introVista, string instalada, string ultimaVista)
    {
        bool mostrar = !introVista;
        return (mostrar, mostrar && instalada != null ? instalada : ultimaVista);
    }
}
