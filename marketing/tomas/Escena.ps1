# Preparar el escenario de las tomas: Popete con una carpeta de datos propia (POPETE_DATOS)
# y las pantallas de demostracion en Edge a pantalla completa, con un perfil aparte.
# Se carga con: . .\tomas\Escena.ps1

$Raiz = (Resolve-Path "$PSScriptRoot\..\..").Path
$Mkt = Join-Path $Raiz 'marketing'
# El Popete del usuario (Restaurar-Popete). Las tomas usan $env:POPETE_EXE si esta: otro compilado, por
# ejemplo con --artifacts-path, cuando el .exe del usuario esta bloqueado o es mas viejo que el codigo.
$ExeUsuario = Join-Path $Raiz 'src\bin\Debug\net10.0-windows10.0.19041.0\Popete.exe'
$Exe = if ($env:POPETE_EXE) { $env:POPETE_EXE } else { $ExeUsuario }
$Edge = 'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
$PerfilEdge = Join-Path $Mkt 'salida\perfil-edge'

function Cerrar-Popete {
    Get-Process Popete -ErrorAction SilentlyContinue | ForEach-Object { $_.Kill(); $_.WaitForExit(5000) | Out-Null }
}

# Carpeta de datos nueva con los ajustes de las tomas (ajustes.json en marketing\tomas\ajustes-<lang>.json).
function Iniciar-Popete([string]$lang, [switch]$Limpio) {
    Cerrar-Popete
    $datos = Join-Path $Mkt "salida\datos-$lang"
    if ($Limpio -and (Test-Path $datos)) { Remove-Item -Recurse -Force $datos }
    New-Item -ItemType Directory -Force $datos | Out-Null
    Copy-Item (Join-Path $PSScriptRoot "ajustes-$lang.json") (Join-Path $datos 'ajustes.json') -Force
    $psi = New-Object System.Diagnostics.ProcessStartInfo $Exe
    $psi.UseShellExecute = $false
    $psi.EnvironmentVariables['POPETE_DATOS'] = $datos
    [System.Diagnostics.Process]::Start($psi) | Out-Null
    Start-Sleep -Seconds 3
}

# Vuelve a abrir el Popete del usuario, con sus datos de siempre.
function Restaurar-Popete {
    Cerrar-Popete
    $psi = New-Object System.Diagnostics.ProcessStartInfo $ExeUsuario
    $psi.UseShellExecute = $false
    $psi.EnvironmentVariables.Remove('POPETE_DATOS')
    [System.Diagnostics.Process]::Start($psi) | Out-Null
}

function Cerrar-Demo {
    Get-CimInstance Win32_Process -Filter "Name='msedge.exe'" |
        Where-Object { $_.CommandLine -like "*perfil-edge*" } |
        ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
    Start-Sleep -Milliseconds 800
}

function Abrir-Demo([string]$pagina, [string]$lang) {
    Cerrar-Demo
    $url = ([Uri](Join-Path $Mkt "demo\$pagina.html")).AbsoluteUri + "?lang=$lang"
    Start-Process $Edge -ArgumentList @("--user-data-dir=`"$PerfilEdge`"", '--no-first-run', '--no-default-browser-check',
        '--disable-features=msEdgeSidebarV2,msHubApps,Translate,TranslateUI', '--force-device-scale-factor=1', '--disable-translate', '--kiosk', $url, '--edge-kiosk-type=fullscreen')
    Start-Sleep -Seconds 4
}
