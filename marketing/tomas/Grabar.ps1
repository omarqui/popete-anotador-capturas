# Tomas reales de Popete para la ficha de la Store: graba cada escena con ffmpeg y saca
# capturas fijas. Toma el raton y el teclado unos minutos: no tocar la PC mientras corre.
#   powershell -NoProfile -ExecutionPolicy Bypass -File marketing\tomas\Grabar.ps1 -Lang es
# Necesita Popete compilado (dotnet build src), ffmpeg en el PATH y Edge.
param([ValidateSet('es', 'en')][string]$Lang = 'es')
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Entrada.ps1"
. "$PSScriptRoot\Escena.ps1"

$G = Get-Content -Raw -Encoding UTF8 "$PSScriptRoot\guion-$Lang.json" | ConvertFrom-Json
$Out = Join-Path $Mkt "salida\tomas-$Lang"
New-Item -ItemType Directory -Force $Out | Out-Null
function Foto([string]$n) { [Entrada]::Shot("$Out\$n.png") }
function Escribir([string]$t) { [Entrada]::Type($t, 45) }
function Tecla($vk) { [Entrada]::Combo($vk) }
function Recortar-En-Lugar([int[]]$r) {
    [Entrada]::Combo($VK.Win, $VK.Shift, $VK.S); Esperar 1100
    [Entrada]::Drag($r, 900); Esperar 1300
}
function Grabar([string]$n) { Iniciar-Grabacion "$Out\$n.mkv" }

Iniciar-Popete $Lang -Limpio
[Entrada]::Jump(1900, 600)

# --- Registro: solo para el historial (sin grabar) ---
Abrir-Demo registro $Lang
Recortar-En-Lugar @(1180,230, 1820,850)
[Entrada]::Drag(@(1262,592, 1738,646), 600); Esperar 900
Escribir $G.registro1; Esperar 300; Tecla $VK.Enter; Esperar 700
Tecla $VK.A; Esperar 200
[Entrada]::Drag(@(1192,690, 1256,742), 400); Esperar 900
Escribir $G.registro2; Esperar 300; Tecla $VK.Enter; Esperar 700
[Entrada]::Glide(1500, 900, 300); Esperar 400; Foto 'registro'
Tecla $VK.Esc; Esperar 500; Tecla $VK.Esc; Esperar 900

# --- Tablero: paleta radial con Espacio ---
Abrir-Demo tablero $Lang
$rec = Grabar 'paleta'
Recortar-En-Lugar @(270,190, 1500,905)
[Entrada]::Glide(900, 600, 500); Esperar 300
[Entrada]::KeyDown($VK.Space); Esperar 600
[Entrada]::Glide(985, 572, 350); Esperar 500; Foto 'paleta'
[Entrada]::KeyUp($VK.Space); Esperar 500
[Entrada]::Drag(@(990,505, 1118,672), 600); Esperar 900
Escribir $G.tablero1; Esperar 300; Tecla $VK.Enter; Esperar 700
Tecla $VK.R; Esperar 200
[Entrada]::Drag(@(1176,478, 1378,846), 600); Esperar 900
Escribir $G.tablero2; Esperar 500; Foto 'tablero-idea'
Tecla $VK.Enter; Esperar 700
[Entrada]::Glide(1450, 860, 400); Esperar 500; Foto 'tablero'
Detener-Grabacion $rec
Tecla $VK.Esc; Esperar 500; Tecla $VK.Esc; Esperar 900

# --- Factura: la escena principal ---
Abrir-Demo factura $Lang
[Entrada]::Jump(1900, 600)
$rec = Grabar 'factura'
Esperar 600
[Entrada]::Combo($VK.Win, $VK.Shift, $VK.S); Esperar 1100
[Entrada]::Glide(272, 186, 600); Esperar 300; Foto 'seleccion'
[Entrada]::Drag(@(272,186, 1896,866), 1000); Esperar 1400
Foto 'factura-vacia'
Tecla $VK.R; Esperar 200
[Entrada]::Drag(@(310,492, 1412,558), 700); Esperar 900
Escribir $G.factura1; Esperar 500; Foto 'factura-idea1'
Tecla $VK.Enter; Esperar 700
Tecla $VK.A; Esperar 200
[Entrada]::Drag(@(770,706, 1003,706), 600); Esperar 900
Escribir $G.factura2; Esperar 300; Tecla $VK.Enter; Esperar 700
Tecla $VK.O; Esperar 200
[Entrada]::Drag(@(1478,534, 1866,610), 700); Esperar 900
Escribir $G.factura3; Esperar 500; Foto 'factura-idea3'
Tecla $VK.Enter; Esperar 800
[Entrada]::Glide(1700, 790, 400); Esperar 600; Foto 'factura'
[Entrada]::Combo($VK.Ctrl, $VK.C); Esperar 1200
Detener-Grabacion $rec

# --- Chat: pegar imagen y notas ---
Abrir-Demo chat $Lang
[Entrada]::Jump(1300, 420); Esperar 400
$rec = Grabar 'chat'
Esperar 500
[Entrada]::Combo($VK.Ctrl, $VK.V); Esperar 1500; Foto 'chat-pegado'
[Entrada]::Glide(1494, 1015, 500); Esperar 300; [Entrada]::Click(); Esperar 9500
[Entrada]::Glide(1300, 420, 400); Esperar 300; Foto 'chat'
Detener-Grabacion $rec

# --- Historial rapido: Alt+` y pegar otra captura en el chat ---
[Entrada]::Glide(1000, 970, 300); [Entrada]::Click(); Esperar 400
$rec = Grabar 'historial'
Esperar 500
[Entrada]::KeyDown($VK.Alt); Esperar 120
Tecla $VK.Oem3; Esperar 1300
Tecla $VK.Oem3; Esperar 1300; Foto 'historial'
[Entrada]::KeyUp($VK.Alt); Esperar 1800; Foto 'historial-pegado'
Detener-Grabacion $rec

# --- Pestanas: abrir tres capturas en el editor ---
foreach ($n in 0, 1, 2) {
    [Entrada]::KeyDown($VK.Alt); Esperar 100; Tecla $VK.Oem3; Esperar 100; [Entrada]::KeyUp($VK.Alt); Esperar 1200
    for ($k = 0; $k -lt $n; $k++) { Tecla $VK.Down; Esperar 250 }
    Tecla $VK.E; Esperar 1800
}
[Entrada]::Combo($VK.Win, $VK.Up); Esperar 1200
[Entrada]::Glide(1700, 700, 300); Esperar 500; Foto 'pestanas'

Cerrar-Demo
Write-Host "Listo: $Out"
