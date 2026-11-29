// ----------------------------------------------------------------------------
//  A qué ventana devolverle el foco al cancelar una captura (con tests)
//
//  NewCapture anota la ventana del frente antes de la foto. Desde la bandeja no
//  es la del usuario: es la ventana oculta del NotifyIcon (WinForms la pasa al
//  frente para mostrar el menú), la barra de tareas o el desplegable de íconos
//  ocultos. Devolverle el foco a una de esas deja el teclado en ninguna parte;
//  sin ventana anotada, Windows activa la siguiente en el orden, la del usuario.
// ----------------------------------------------------------------------------
static class ForegroundTarget
{
    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetClassName(IntPtr hwnd, System.Text.StringBuilder name, int max);

    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);

    [DllImport("user32.dll")]
    static extern bool IsWindowVisible(IntPtr hwnd);

    static readonly string[] ShellClasses =
    {
        "Shell_TrayWnd", "Shell_SecondaryTrayWnd", "TopLevelWindowForOverflowXamlIsland", "NotifyIconOverflowWindow",
    };

    /// <summary>Si se le puede devolver el foco: no la barra de tareas ni sus desplegables, ni una ventana oculta de Popete.</summary>
    public static bool IsUsable(string className, bool ownProcess, bool visible) =>
        !ShellClasses.Contains(className) && !(ownProcess && !visible);

    /// <summary>La ventana del frente si sirve para devolverle el foco; si no, IntPtr.Zero.</summary>
    public static IntPtr Current()
    {
        var hwnd = GetForegroundWindow();
        if (hwnd == IntPtr.Zero) return IntPtr.Zero;
        var name = new System.Text.StringBuilder(256);
        GetClassName(hwnd, name, name.Capacity);
        GetWindowThreadProcessId(hwnd, out uint pid);
        bool own = pid == (uint)Environment.ProcessId;
        return IsUsable(name.ToString(), own, IsWindowVisible(hwnd)) ? hwnd : IntPtr.Zero;
    }
}
