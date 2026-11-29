// ----------------------------------------------------------------------------
//  Qué hace el hook de teclado con cada tecla (la parte sin Win32, con tests)
//
//  Win+Shift+S (sin Ctrl ni Alt) e Impr Pant (sola o con Shift) disparan la
//  captura propia, y la tecla no le llega a Windows (ni abajo, ni repetida, ni
//  arriba): así no abre Recortes. Alt+Impr Pant, Ctrl+Impr Pant y Win+Impr Pant
//  siguen siendo de Windows. Mientras se elige el recuadro o corre la cuenta
//  regresiva, Esc cancela (ni la selección ni la cuenta tienen el foco seguro) y
//  se traga: así el menú que se quería capturar no se cierra. Con Shortcuts en
//  false (atajos en pausa, gancho puesto solo para la cuenta) únicamente queda
//  Esc. El estado de los modificadores sale de los mismos eventos: las teclas
//  inyectadas (la de relleno de Popete, las de otros programas) no lo cambian.
// ----------------------------------------------------------------------------
enum SnipKeyAction { Pass, Swallow, Trigger, Cancel }

sealed class SnipKeys
{
    const int VK_S = 0x53, VK_SNAPSHOT = 0x2C, VK_ESCAPE = 0x1B;
    static readonly int[] WinKeys = { 0x5B, 0x5C };
    static readonly int[] ShiftKeys = { 0x10, 0xA0, 0xA1 };
    static readonly int[] CtrlKeys = { 0x11, 0xA2, 0xA3 };
    static readonly int[] AltKeys = { 0x12, 0xA4, 0xA5 };

    readonly HashSet<int> _held = new HashSet<int>(); // modificadores apretados
    readonly HashSet<int> _swallowed = new HashSet<int>(); // la de abajo se tragó: la repetición y la de arriba también
    readonly Func<int, bool> _isDown;
    readonly Func<bool> _ready;
    bool _escSwallowed;

    /// <param name="isDown">
    /// Si el sistema da la tecla por apretada (GetAsyncKeyState). El hook no ve todas las que se
    /// sueltan: Win+L suelta Win en el escritorio seguro, y con una ventana de administrador al frente
    /// Windows no le pasa sus teclas. Sin confirmar, una Win «trabada» haría que una S mayúscula
    /// cualquiera disparara la captura.
    /// </param>
    /// <param name="ready">Si Popete puede atender la captura ya (no está colgado): si no, la combinación le llega a Windows.</param>
    public SnipKeys(Func<int, bool> isDown = null, Func<bool> ready = null)
    {
        _isDown = isDown;
        _ready = ready;
    }

    /// <summary>Se está eligiendo el recuadro: Esc cancela.</summary>
    public bool Selecting { get; set; }

    /// <summary>Corre la cuenta regresiva de una captura con retraso: Esc cancela.</summary>
    public bool Counting { get; set; }

    /// <summary>Win+Shift+S e Impr Pant disparan. En false (atajos en pausa) solo queda Esc.</summary>
    public bool Shortcuts { get; set; } = true;

    public SnipKeyAction OnKey(int vk, bool down, bool injected)
    {
        if (injected) return SnipKeyAction.Pass;

        if (IsModifier(vk))
        {
            if (down) _held.Add(vk);
            else _held.Remove(vk);
            return SnipKeyAction.Pass;
        }

        if (vk == VK_S || vk == VK_SNAPSHOT)
        {
            if (!down)
                return _swallowed.Remove(vk) ? SnipKeyAction.Swallow : SnipKeyAction.Pass;
            if (_swallowed.Contains(vk))
            {
                if (_isDown == null || _isDown(vk)) return SnipKeyAction.Swallow; // repetición
                _swallowed.Remove(vk); // la de arriba se soltó donde el hook no la vio
            }
            if (!Shortcuts) return SnipKeyAction.Pass;
            if (_isDown != null) _held.RemoveWhere(m => !_isDown(m)); // los que se soltaron sin verse
            if (!(vk == VK_S ? IsSnipCombo() : IsPrintScreenCombo())) return SnipKeyAction.Pass;
            if (_ready != null && !_ready()) return SnipKeyAction.Pass; // Popete ocupado: que lo atienda Windows
            _swallowed.Add(vk);
            return SnipKeyAction.Trigger;
        }

        if (vk == VK_ESCAPE)
        {
            if (!down)
            {
                if (!_escSwallowed) return SnipKeyAction.Pass;
                _escSwallowed = false;
                return SnipKeyAction.Swallow;
            }
            if (!Selecting && !Counting) return SnipKeyAction.Pass;
            _escSwallowed = true;
            return SnipKeyAction.Cancel;
        }

        return SnipKeyAction.Pass;
    }

    /// <summary>Win+Shift (sin Ctrl ni Alt).</summary>
    bool IsSnipCombo() => Any(WinKeys) && Any(ShiftKeys) && !Any(CtrlKeys) && !Any(AltKeys);

    /// <summary>Impr Pant sola o con Shift: con Alt (ventana activa), Ctrl o Win es de Windows.</summary>
    bool IsPrintScreenCombo() => !Any(WinKeys) && !Any(CtrlKeys) && !Any(AltKeys);

    static bool IsModifier(int vk) =>
        WinKeys.Contains(vk) || ShiftKeys.Contains(vk) || CtrlKeys.Contains(vk) || AltKeys.Contains(vk);

    bool Any(int[] keys) => keys.Any(_held.Contains);
}
