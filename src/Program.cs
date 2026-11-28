// ============================================================================
//  Popete · notas visuales para la IA (.NET 10, WPF + WinForms)
//
//  Ejecutar:   dotnet run --project src
//  Publicar:   dotnet publish src   (genera un .exe)
//
//  Queda en la bandeja del sistema. Cada imagen NUEVA que llega al
//  portapapeles (Impr Pant, Win+Shift+S, Recortes...) abre un editor.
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
    [STAThread]
    public static void Main(string[] args)
    {
        using var mutex = new Mutex(true, @"Local\Popete_InstanciaUnica", out bool esPrimera);
        if (!esPrimera) return; // ya hay una instancia corriendo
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
