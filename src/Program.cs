// ============================================================================
//  Popete · notas visuales para la IA (.NET 10, WPF + WinForms)
//
//  Ejecutar:   dotnet run --project src
//  Publicar:   dotnet publish src   (genera un .exe)
//
//  Queda en la bandeja del sistema. Win+Shift+S, Impr Pant o un clic en el
//  ícono abren la selección de Popete, y la captura se anota en su lugar o en
//  una pestaña. Con un ajuste, también las imágenes nuevas del portapapeles.
//  Cada captura se guarda en un historial con sus anotaciones y puede
//  retomarse desde el ícono de la bandeja.
//
//  Historial: %LOCALAPPDATA%\Popete\Historial\<fecha-hora>\
//     original.png   captura sin editar
//     trazos.isf     trazos (lápiz, resaltador, formas)
//     textos.json    textos
//     anotada.png    imagen con las anotaciones
//     miniatura.png  vista previa pequeña
//     meta.json      fechas, tamaño y huellas para detectar duplicados
// ============================================================================

public static class Program
{
    // El mutex de instancia única vive en un campo para que Restart pueda soltarlo antes de lanzar la nueva.
    static Mutex _mutex;
    static bool _ownsMutex;

    /// <summary>El idioma con el que arrancó esta sesión (Ajustes lo usa para saber si hace falta reiniciar).</summary>
    public static string IdiomaInicial { get; private set; } = "es";

    [STAThread]
    public static void Main(string[] args)
    {
        _mutex = new Mutex(true, @"Local\Popete_InstanciaUnica", out bool esPrimera);
        _ownsMutex = esPrimera;
        try
        {
            if (!esPrimera)
            {
                // Un reinicio lanza la nueva mientras la vieja todavía se cierra: espera su turno.
                if (!args.Contains("--reinicio")) return; // ya hay una instancia corriendo
                try { _ownsMutex = _mutex.WaitOne(TimeSpan.FromSeconds(10)); }
                catch (AbandonedMutexException) { _ownsMutex = true; } // la anterior murió sin soltarlo: ahora es nuestro
                if (!_ownsMutex) return;
            }
            Run();
        }
        finally
        {
            ReleaseMutex();
            _mutex.Dispose();
        }
    }

    static void ReleaseMutex()
    {
        if (!_ownsMutex) return;
        _ownsMutex = false;
        try { _mutex.ReleaseMutex(); } catch (ApplicationException) { /* otro hilo: no debería pasar */ }
    }

    /// <summary>
    /// Reinicia Popete (para aplicar el idioma en todo): guarda y cierra la ventana del editor
    /// (las pestañas vuelven después), suelta el mutex, lanza otra instancia y se cierra.
    /// </summary>
    public static void Restart()
    {
        // El mutex NO se suelta aquí: esta instancia todavía tiene el atajo global y el hook del teclado.
        // Se suelta al final de Main, cuando ya se cerró todo; la nueva espera ese momento (WaitOne).
        try
        {
            Process.Start(new ProcessStartInfo(Environment.ProcessPath, "--reinicio") { UseShellExecute = false });
        }
        catch (Exception ex)
        {
            AppInfo.LogError(ex);
            return; // no se pudo lanzar la nueva: Popete sigue funcionando
        }
        EditorShell.CloseWindow();
        Application.Current.Shutdown();
    }

    static void Run()
    {
        // Tampoco junto a una versión anterior con el nombre viejo: usaría la misma carpeta de datos
        if (Mutex.TryOpenExisting(@"Local\AnotadorCapturas_InstanciaUnica", out var vieja)) { vieja.Dispose(); return; }

        AppInfo.MigrateLegacy();

        // Idioma: quien ya usaba Popete (había ajustes.json sin Idioma) sigue en español; una instalación nueva sigue a Windows.
        // Va aquí y no en Load para que los tests de deserialización vean el null.
        var ajustes = AppSettings.Current;
        var idiomaAntes = ajustes.Idioma;
        ajustes.Idioma = Idiomas.Inicial(AppSettings.HadFile, idiomaAntes);
        if (AppSettings.HadFile && idiomaAntes == null)
        {
            try { ajustes.Save(); } catch { /* no se pudo guardar: se reintenta en el próximo arranque */ }
        }
        T.Fijar(Idiomas.Resolver(ajustes.Idioma.Value, Idiomas.CulturaWindows()));
        IdiomaInicial = T.Lang;

        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        // Red de seguridad: un error suelto (por ejemplo, algo raro en el portapapeles) se anota
        // en errores.log y la app sigue en la bandeja en vez de cerrarse.
        app.DispatcherUnhandledException += (s, e) =>
        {
            AppInfo.LogError(e.Exception);
            e.Handled = true;
        };
        Theme.Init();
        using var host = new CaptureHost(app);
        host.Start();
        app.Run();
    }
}
