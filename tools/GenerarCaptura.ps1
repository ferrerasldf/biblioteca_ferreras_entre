<#
.SYNOPSIS
    Convierte la salida de un comando de terminal en una imagen PNG con
    apariencia de consola. Se usa para documentar los avances en el README.

.USO
    powershell -File tools/GenerarCaptura.ps1 -Entrada capturas/txt/migracion.txt -Salida capturas/01-migracion.png -Titulo "dotnet ef migrations add InitialCreate"
#>
param(
    [Parameter(Mandatory = $true)][string]$Entrada,
    [Parameter(Mandatory = $true)][string]$Salida,
    [string]$Titulo = ""
)

Add-Type -AssemblyName System.Drawing

$texto = Get-Content -LiteralPath $Entrada -Raw -Encoding UTF8
if ($null -eq $texto) { $texto = "" }
$lineas = $texto -replace "`r`n", "`n" -split "`n"

# Se limita el ancho para que la imagen no quede gigante
$limite = 110
$partes = @()
foreach ($l in $lineas) {
    if ($l.Length -le $limite) { $partes += $l }
    else {
        for ($i = 0; $i -lt $l.Length; $i += $limite) {
            $partes += $l.Substring($i, [Math]::Min($limite, $l.Length - $i))
        }
    }
}
$lineas = $partes

$fondo      = [System.Drawing.Color]::FromArgb(12, 12, 12)      # negro consola
$barra      = [System.Drawing.Color]::FromArgb(45, 45, 48)      # barra de título
$colorTexto = [System.Drawing.Color]::FromArgb(204, 204, 204)   # gris claro
$colorTit   = [System.Drawing.Color]::FromArgb(255, 255, 255)
$verde      = [System.Drawing.Color]::FromArgb(106, 153, 65)    # verde de prompt

$fuente      = New-Object System.Drawing.Font("Consolas", 13)
$fuenteTitulo = New-Object System.Drawing.Font("Segoe UI Semibold", 12)

$bmp = New-Object System.Drawing.Bitmap(1, 1)
$g   = [System.Drawing.Graphics]::FromImage($bmp)
$g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::ClearTypeGridFit

$alturaLinea = [Math]::Ceiling($fuente.GetHeight($g))
$padding     = 18
$barraAlto   = 38

# Ancho total: la línea más larga o el título
$anchoTexto = 0
foreach ($l in $lineas) {
    $w = [Math]::Ceiling($g.MeasureString($l, $fuente).Width)
    if ($w -gt $anchoTexto) { $anchoTexto = $w }
}
$anchoTitulo = if ($Titulo) { [Math]::Ceiling($g.MeasureString($Titulo, $fuenteTitulo).Width) } else { 0 }
$ancho = [int][Math]::Max($anchoTexto, $anchoTitulo) + ($padding * 2)
if ($ancho -lt 700) { $ancho = 700 }

$alto = [int]($barraAlto + ($alturaLinea * $lineas.Count) + ($padding * 2))
if ($Titulo) { $alto += 8 }
if ($alto -lt 220) { $alto = 220 }
if ($ancho -gt 3000) { $ancho = 3000 }
if ($alto -gt 4000) { $alto = 4000 }

$bmp.Dispose()
$bmp = New-Object System.Drawing.Bitmap($ancho, $alto)
$g   = [System.Drawing.Graphics]::FromImage($bmp)
$g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::ClearTypeGridFit
$g.SmoothingMode     = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias

$rellenoBarra = New-Object System.Drawing.SolidBrush($barra)
$rellenoFondo = New-Object System.Drawing.SolidBrush($fondo)
$lapizTexto   = New-Object System.Drawing.SolidBrush($colorTexto)
$lapizTit     = New-Object System.Drawing.SolidBrush($colorTit)
$lapizVerde   = New-Object System.Drawing.SolidBrush($verde)

$g.FillRectangle($rellenoFondo, 0, 0, $ancho, $alto)
$g.FillRectangle($rellenoBarra, 0, 0, $ancho, $barraAlto)

# Tres circulitos de ventana
$coloresSemaforo = @(
    [System.Drawing.Color]::FromArgb(255, 95, 86),
    [System.Drawing.Color]::FromArgb(255, 189, 46),
    [System.Drawing.Color]::FromArgb(39, 201, 63)
)
$coloresSemaforo | ForEach-Object -Begin { $x = 14 } -Process {
    $lapiz = New-Object System.Drawing.SolidBrush($_)
    $g.FillEllipse($lapiz, $x, 14, 12, 12)
    $lapiz.Dispose()
    $x += 22
}

if ($Titulo) {
    $g.DrawString($Titulo, $fuenteTitulo, $lapizTit, 90, 10)
}

# Línea de prompt con el símbolo de la ruta
$y = $barraAlto + $padding
foreach ($l in $lineas) {
    $brush = if ($l -match '^(PS |> |C:\\|F:\\|\$ )') { $lapizVerde } else { $lapizTexto }
    $g.DrawString($l, $fuente, $brush, $padding, $y)
    $y += $alturaLinea
}

$dir = Split-Path -Parent $Salida
if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }

$bmp.Save($Salida, [System.Drawing.Imaging.ImageFormat]::Png)

$g.Dispose(); $bmp.Dispose()
$rellenoBarra.Dispose(); $rellenoFondo.Dispose()
$lapizTexto.Dispose(); $lapizTit.Dispose(); $lapizVerde.Dispose()
$fuente.Dispose(); $fuenteTitulo.Dispose()

Write-Output "Generada: $Salida ($ancho x $alto)"
