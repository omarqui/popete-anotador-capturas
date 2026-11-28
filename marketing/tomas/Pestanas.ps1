# Repite solo la toma de pestanas (captura 7) con los datos que dejo Grabar.ps1, abriendo la
# factura al final para que quede elegida.
#   powershell -NoProfile -ExecutionPolicy Bypass -File marketing\tomas\Pestanas.ps1 -Lang es
param([ValidateSet('es', 'en')][string]$Lang = 'es')
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Entrada.ps1"
. "$PSScriptRoot\Escena.ps1"

Remove-Item (Join-Path $Mkt "salida\datos-$Lang\ventana.json") -ErrorAction SilentlyContinue
Iniciar-Popete $Lang
Abrir-Demo chat $Lang
[Entrada]::Jump(1300, 420)
# En el historial: 0 = factura (la mas reciente), 1 = tablero, 2 = registro
foreach ($n in 2, 1, 0) {
    [Entrada]::KeyDown($VK.Alt); Esperar 100; [Entrada]::Combo($VK.Oem3); Esperar 100; [Entrada]::KeyUp($VK.Alt); Esperar 1200
    for ($k = 0; $k -lt $n; $k++) { [Entrada]::Combo($VK.Down); Esperar 250 }
    [Entrada]::Combo($VK.E); Esperar 1800
}
[Entrada]::Combo($VK.Win, $VK.Up); Esperar 1200
[Entrada]::Glide(1700, 700, 300); Esperar 500
[Entrada]::Shot((Join-Path $Mkt "salida\tomas-$Lang\pestanas.png"))
Cerrar-Demo
Cerrar-Popete
