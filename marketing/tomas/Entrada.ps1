# Raton y teclado simulados (SendInput), capturas de pantalla y grabacion con ffmpeg,
# para las tomas de la ficha de la Store. Se carga con: . .\tomas\Entrada.ps1
# Sin tildes: PowerShell 5.1 lee mal UTF-8 sin BOM (los textos con tildes van en los .json).

if (-not ('Entrada' -as [type])) {
Add-Type -ReferencedAssemblies System.Drawing, System.Windows.Forms -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
using System.Threading;

public static class Entrada
{
    [StructLayout(LayoutKind.Sequential)] struct MOUSEINPUT { public int dx, dy; public uint mouseData, dwFlags, time; public IntPtr extra; }
    [StructLayout(LayoutKind.Sequential)] struct KEYBDINPUT { public ushort wVk, wScan; public uint dwFlags, time; public IntPtr extra; }
    [StructLayout(LayoutKind.Explicit)] struct UNION { [FieldOffset(0)] public MOUSEINPUT mi; [FieldOffset(0)] public KEYBDINPUT ki; }
    [StructLayout(LayoutKind.Sequential)] struct INPUT { public uint type; public UNION u; }
    [DllImport("user32.dll")] static extern uint SendInput(uint n, INPUT[] inputs, int size);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] static extern uint MapVirtualKey(uint code, uint type);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }

    const uint MOVE = 0x1, LDOWN = 0x2, LUP = 0x4, RDOWN = 0x8, RUP = 0x10, MDOWN = 0x20, MUP = 0x40, WHEEL = 0x800, ABS = 0x8000;
    const uint KEYUP = 0x2, UNICODE = 0x4, EXTENDED = 0x1;
    public static int W = 1920, H = 1080;

    static void Send(INPUT i) { SendInput(1, new[] { i }, Marshal.SizeOf(typeof(INPUT))); }
    static void Mouse(uint flags, int x = 0, int y = 0, int data = 0)
    {
        var i = new INPUT { type = 0 };
        i.u.mi.dwFlags = flags; i.u.mi.mouseData = (uint)data;
        if ((flags & ABS) != 0) { i.u.mi.dx = (int)Math.Round(x * 65535.0 / (W - 1)); i.u.mi.dy = (int)Math.Round(y * 65535.0 / (H - 1)); }
        Send(i);
    }
    public static POINT Pos() { POINT p; GetCursorPos(out p); return p; }
    public static void Jump(int x, int y) { Mouse(MOVE | ABS, x, y); }

    /// <summary>Mueve el raton hasta (x, y) en ms milisegundos, con aceleracion suave.</summary>
    public static void Glide(int x, int y, int ms)
    {
        var p = Pos(); int steps = Math.Max(1, ms / 8);
        for (int k = 1; k <= steps; k++)
        {
            double t = (double)k / steps, e = t < .5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;
            Jump((int)Math.Round(p.X + (x - p.X) * e), (int)Math.Round(p.Y + (y - p.Y) * e));
            Thread.Sleep(8);
        }
    }
    public static void Down() { Mouse(LDOWN); }
    public static void Up() { Mouse(LUP); }
    public static void RightClick() { Mouse(RDOWN); Thread.Sleep(40); Mouse(RUP); }
    public static void Click() { Down(); Thread.Sleep(50); Up(); }
    public static void Wheel(int clicks) { Mouse(WHEEL, 0, 0, clicks * 120); }

    /// <summary>Arrastra con el boton izquierdo por los puntos dados (x0, y0, x1, y1, ...), ms por tramo.</summary>
    public static void Drag(int[] pts, int msPorTramo)
    {
        Glide(pts[0], pts[1], 250); Thread.Sleep(80); Down(); Thread.Sleep(60);
        for (int k = 2; k + 1 < pts.Length; k += 2) Glide(pts[k], pts[k + 1], msPorTramo);
        Thread.Sleep(60); Up();
    }

    static bool Extended(ushort vk) { return vk >= 0x21 && vk <= 0x2E || vk == 0x5B || vk == 0x5C || vk == 0x6F; }
    public static void KeyDown(ushort vk)
    {
        var i = new INPUT { type = 1 }; i.u.ki.wVk = vk; i.u.ki.wScan = (ushort)MapVirtualKey(vk, 0);
        i.u.ki.dwFlags = Extended(vk) ? EXTENDED : 0; Send(i);
    }
    public static void KeyUp(ushort vk)
    {
        var i = new INPUT { type = 1 }; i.u.ki.wVk = vk; i.u.ki.wScan = (ushort)MapVirtualKey(vk, 0);
        i.u.ki.dwFlags = KEYUP | (Extended(vk) ? EXTENDED : 0); Send(i);
    }
    /// <summary>Combinacion: las teclas se aprietan en orden y se sueltan al reves.</summary>
    public static void Combo(params ushort[] vks)
    {
        foreach (var v in vks) { KeyDown(v); Thread.Sleep(30); }
        Thread.Sleep(60);
        for (int k = vks.Length - 1; k >= 0; k--) { KeyUp(vks[k]); Thread.Sleep(20); }
    }
    /// <summary>Escribe texto caracter por caracter (Unicode), con una pausa por letra.</summary>
    public static void Type(string text, int ms)
    {
        var rnd = new Random(7);
        foreach (char c in text)
        {
            if (c == '\n') { Combo(0x0D); Thread.Sleep(ms); continue; }
            var d = new INPUT { type = 1 }; d.u.ki.wScan = c; d.u.ki.dwFlags = UNICODE; Send(d);
            var u = new INPUT { type = 1 }; u.u.ki.wScan = c; u.u.ki.dwFlags = UNICODE | KEYUP; Send(u);
            Thread.Sleep(ms + rnd.Next(-ms / 3, ms / 3 + 1));
        }
    }

    public static void Shot(string path)
    {
        using (var bmp = new System.Drawing.Bitmap(W, H))
        using (var g = System.Drawing.Graphics.FromImage(bmp))
        {
            g.CopyFromScreen(0, 0, 0, 0, bmp.Size);
            bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
'@
}

# Teclas virtuales mas usadas
$VK = @{ Shift = 0x10; Ctrl = 0x11; Alt = 0x12; Win = 0x5B; Esc = 0x1B; Enter = 0x0D; Tab = 0x09; Space = 0x20; Del = 0x2E;
         S = 0x53; C = 0x43; V = 0x56; H = 0x48; A = 0x41; R = 0x52; P = 0x50; O = 0x4F; E = 0x45; Oem3 = 0xC0; Down = 0x28; Up = 0x26 }

function Esperar([int]$ms) { Start-Sleep -Milliseconds $ms }

# Grabacion de la pantalla con ffmpeg (gdigrab). Devuelve el proceso; Detener-Grabacion lo cierra con 'q'.
function Iniciar-Grabacion([string]$archivo) {
    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = (Get-Command ffmpeg).Source
    $psi.Arguments = "-y -hide_banner -loglevel error -f gdigrab -framerate 30 -draw_mouse 1 -i desktop -c:v libx264 -preset ultrafast -crf 10 -pix_fmt yuv444p `"$archivo`""
    $psi.UseShellExecute = $false; $psi.RedirectStandardInput = $true; $psi.CreateNoWindow = $true
    $p = [System.Diagnostics.Process]::Start($psi)
    Start-Sleep -Milliseconds 900
    return $p
}
function Detener-Grabacion($p) {
    Start-Sleep -Milliseconds 400
    $p.StandardInput.Write('q'); $p.StandardInput.Flush()
    if (-not $p.WaitForExit(15000)) { $p.Kill() }
}
