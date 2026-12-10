<#
.SYNOPSIS
    Convierte la salida de un comando de terminal en imagen(es) PNG con
    apariencia de consola. Si el texto no cabe en una sola imagen, genera
    varias paginas (archivo_1.png, archivo_2.png...).

.USO
    powershell -File tools/GenerarCaptura.ps1 -Entrada capturas/txt/migracion.txt `
               -Salida capturas/01-migracion.png -Titulo "dotnet ef migrations add"
#>
param(
    [Parameter(Mandatory = $true)][string]$Entrada,
    [Parameter(Mandatory = $true)][string]$Salida,
    [string]$Titulo = "",
    [int]$AltoMaximo = 3400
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

$fondo      = [System.Drawing.Color]::FromArgb(12, 12, 12)
$barra      = [System.Drawing.Color]::FromArgb(45, 45, 48)
$colorTexto = [System.Drawing.Color]::FromArgb(204, 204, 204)
$colorTit   = [System.Drawing.Color]::FromArgb(255, 255, 255)
$verde      = [System.Drawing.Color]::FromArgb(106, 153, 65)

$fuente       = New-Object System.Drawing.Font("Consolas", 13)
$fuenteTitulo = New-Object System.Drawing.Font("Segoe UI Semibold", 12)

$med = New-Object System.Drawing.Bitmap(1, 1)
$g   = [System.Drawing.Graphics]::FromImage($med)
$g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::ClearTypeGridFit

$alturaLinea = [int][Math]::Ceiling($fuente.GetHeight($g))
$padding     = 18
$barraAlto   = 38

$anchoTexto = 0
foreach ($l in $lineas) {
    $w = [int][Math]::Ceiling($g.MeasureString($l, $fuente).Width)
    if ($w -gt $anchoTexto) { $anchoTexto = $w }
}
$anchoTitulo = 0
if ($Titulo) { $anchoTitulo = [int][Math]::Ceiling($g.MeasureString($Titulo, $fuenteTitulo).Width) }

$ancho = [Math]::Max($anchoTexto, $anchoTitulo) + ($padding * 2)
if ($ancho -lt 700) { $ancho = 700 }
if ($ancho -gt 3000) { $ancho = 3000 }

# Lineas que caben en una pagina
$cabecera = $barraAlto + ($padding * 2)
$porPagina = [Math]::Max(1, [Math]::Floor(($AltoMaximo - $cabecera) / $alturaLinea))

$paginas = [Math]::Ceiling($lineas.Count / [Math]::Max(1, $porPagina))
if ($paginas -lt 1) { $paginas = 1 }

$extension = [System.IO.Path]::GetExtension($Salida)
$base = $Salida.Substring(0, $Salida.Length - $extension.Length)

for ($p = 0; $p -lt $paginas; $p++) {
    $inicio = $p * $porPagina
    $fin = [Math]::Min($inicio + $porPagina, $lineas.Count) - 1
    if ($fin -lt $inicio) { $fin = $inicio }
    $trozo = @()
    if ($inicio -le $fin) { $trozo = $lineas[$inicio..$fin] }

    $alto = $cabecera + ($alturaLinea * $trozo.Count) + 8
    if ($alto -lt 220) { $alto = 220 }

    $bmp = New-Object System.Drawing.Bitmap($ancho, $alto)
    $g   = [System.Drawing.Graphics]::FromImage($bmp)
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::ClearTypeGridFit
    $g.SmoothingMode     = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias

    $rellenoBarra = New-Object System.Drawing.SolidBrush($barra)
    $rellenoFondo = New-Object System.Drawing.SolidBrush($fondo)
    $lapizTexto   = New-Object System.Drawing.SolidBrush($colorTexto)
    $lapizTit     = New-Object System.Drawing.SolidBrush($colorTit)

    $g.FillRectangle($rellenoFondo, 0, 0, $ancho, $alto)
    $g.FillRectangle($rellenoBarra, 0, 0, $ancho, $barraAlto)

    $colores = @(
        [System.Drawing.Color]::FromArgb(255, 95, 86),
        [System.Drawing.Color]::FromArgb(255, 189, 46),
        [System.Drawing.Color]::FromArgb(39, 201, 63)
    )
    $x = 14
    foreach ($c in $colores) {
        $lapiz = New-Object System.Drawing.SolidBrush($c)
        $g.FillEllipse($lapiz, $x, 14, 12, 12)
        $lapiz.Dispose()
        $x += 22
    }

    $tituloPagina = $Titulo
    if ($paginas -gt 1) { $tituloPagina = $Titulo + "  [pagina " + ($p + 1) + "/" + $paginas + "]" }
    if ($tituloPagina) { $g.DrawString($tituloPagina, $fuenteTitulo, $lapizTit, 90, 10) }

    $y = $barraAlto + $padding
    foreach ($l in $trozo) {
        $brush = if ($l -match '^(PS |> |C:\\|F:\\|\$ )') { New-Object System.Drawing.SolidBrush($verde) } else { $lapizTexto }
        $g.DrawString($l, $fuente, $brush, $padding, $y)
        if ($brush -ne $lapizTexto) { $brush.Dispose() }
        $y += $alturaLinea
    }

    $destino = $Salida
    if ($paginas -gt 1) { $destino = $base + "_" + ($p + 1) + $extension }

    $dir = Split-Path -Parent $destino
    if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }

    $bmp.Save($destino, [System.Drawing.Imaging.ImageFormat]::Png)

    $g.Dispose(); $bmp.Dispose()
    $rellenoBarra.Dispose(); $rellenoFondo.Dispose()
    $lapizTexto.Dispose(); $lapizTit.Dispose()

    Write-Output ("Generada: $destino ($ancho x $alto)")
}

$med.Dispose()
$fuente.Dispose()
$fuenteTitulo.Dispose()
