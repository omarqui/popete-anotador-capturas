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

    [DllImport("user32.dll")]
    static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extraInfo);

    /// <summary>
    /// Clic en el ícono de Popete dentro del desplegable de íconos ocultos: Windows lo deja abierto (y
    /// saldría en la foto). Si es lo que está al frente, se cierra con Esc.
    /// </summary>
    public static void CloseTrayOverflow()
    {
        var hwnd = GetForegroundWindow();
        if (hwnd == IntPtr.Zero) return;
        var name = new System.Text.StringBuilder(256);
        GetClassName(hwnd, name, name.Capacity);
        if (name.ToString() is not ("TopLevelWindowForOverflowXamlIsland" or "NotifyIconOverflowWindow")) return;
        const byte VK_ESCAPE = 0x1B;
        const uint KEYEVENTF_KEYUP = 0x2;
        keybd_event(VK_ESCAPE, 0, 0, UIntPtr.Zero);
        keybd_event(VK_ESCAPE, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
    }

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
