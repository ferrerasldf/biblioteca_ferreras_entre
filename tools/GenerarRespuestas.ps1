# Recorre los endpoints y deja en capturas/txt/11-respuestas.txt las respuestas
# agrupadas en POSITIVAS y NEGATIVAS, con el codigo de estado real de cada una.
Add-Type -AssemblyName System.Net.Http

$base = "http://localhost:5138"
$salida = New-Object System.Collections.Generic.List[string]

function SinAcentos($t) {
    if ($null -eq $t) { return $t }
    $s = [string]$t
    $s = $s -replace [string][char]0x00B7, "." -replace [string][char]0x2026, "..."
    $s = $s.Normalize([System.Text.NormalizationForm]::FormD)
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $s.ToCharArray()) {
        $cat = [System.Globalization.CharUnicodeInfo]::GetUnicodeCategory($c)
        if ($cat -eq [System.Globalization.UnicodeCategory]::NonSpacingMark) { continue }
        if ([int]$c -gt 127) { [void]$sb.Append("?") } else { [void]$sb.Append($c) }
    }
    return $sb.ToString().Normalize([System.Text.NormalizationForm]::FormC)
}

function Peticion($metodo, $ruta, $json, $token) {
    $p = @{ Uri = $base + $ruta; Method = $metodo; ContentType = "application/json" }
    if ($null -ne $json) { $p.Body = [System.Text.Encoding]::UTF8.GetBytes($json) }
    if ($token) { $p.Headers = @{ Authorization = "Bearer $token" } }
    try {
        $r = Invoke-WebRequest @p -UseBasicParsing
        return @{ Codigo = [int]$r.StatusCode; Cuerpo = $r.Content }
    }
    catch {
        $resp = $_.Exception.Response
        if ($null -eq $resp) { return @{ Codigo = 0; Cuerpo = "SIN RESPUESTA" } }
        $ld = New-Object System.IO.StreamReader($resp.GetResponseStream(), [System.Text.Encoding]::UTF8)
        $cuerpo = $ld.ReadToEnd(); $ld.Dispose()
        return @{ Codigo = [int]$resp.StatusCode; Cuerpo = $cuerpo }
    }
}

function Formatear($t) {
    try { return ($t | ConvertFrom-Json | ConvertTo-Json -Depth 6) }
    catch { return $t }
}

function Registrar($lista, $titulo, $metodo, $ruta, $json, $token, $esperado) {
    $r = Peticion $metodo $ruta $json $token
    $acepta = @($esperado)
    $ok = if ($acepta -contains $r.Codigo) { "OK" } else { "INESPERADO (esperaba $esperado)" }
    $lista.Add("")
    $lista.Add(("> {0} {1}   -> HTTP {2}   [{3}]" -f $metodo, $ruta, $r.Codigo, $ok))
    if ($r.Cuerpo) {
        $lista.Add((Formatear $r.Cuerpo))
    }
    elseif ($r.Codigo -eq 401 -or $r.Codigo -eq 403) {
        $lista.Add("(sin cuerpo: lo genera el middleware de JWT, no el controller)")
    }
}

# --- token de admin y de usuario normal ---
$loginAdmin = Peticion "POST" "/auth/login" '{"usuario":"admin","clave":"admin123"}' $null
$tokenAdmin = $null
try { $tokenAdmin = ($loginAdmin.Cuerpo | ConvertFrom-Json).token } catch {}

$loginUser = Peticion "POST" "/auth/login" '{"usuario":"usuario","clave":"usuario123"}' $null
$tokenUser = $null
try { $tokenUser = ($loginUser.Cuerpo | ConvertFrom-Json).token } catch {}

$salida.Add("RESPUESTAS REALES DE LOS ENDPOINTS - Biblioteca Ferreras API")
$salida.Add(("Fecha: " + (Get-Date -Format "yyyy-MM-dd HH:mm:ss") + "   URL: " + $base))
$salida.Add("")

# ============================ POSITIVAS ============================
$salida.Add("=" * 76)
$salida.Add("  RESPUESTAS POSITIVAS  (200 y 201)")
$salida.Add("=" * 76)

Registrar $salida "GET /libros/antes-de-2000" "GET" "/libros/antes-de-2000" $null $null 200
Registrar $salida "GET /prestamos/no-devueltos" "GET" "/prestamos/no-devueltos" $null $null 200
Registrar $salida "POST /auth/login" "POST" "/auth/login" '{"usuario":"admin","clave":"admin123"}' $null 200
if ($tokenAdmin) {
    Registrar $salida "POST /libros con token admin" "POST" "/libros" `
        '{"titulo":"Libro de prueba positiva","autor_id":2,"anio_publicacion":1974,"genero":"Novela"}' $tokenAdmin 201
    Registrar $salida "PUT /prestamos/1 devolviendo" "PUT" "/prestamos/1" `
        '{"fecha_devolucion":"2026-12-10"}' $tokenAdmin 200
    # 200 en la primera corrida, 404 si ya se borró en una anterior
    Registrar $salida "DELETE /prestamos/12" "DELETE" "/prestamos/12" $null $tokenAdmin @(200, 404)
}

# ============================ NEGATIVAS ============================
$salida.Add("")
$salida.Add("=" * 76)
$salida.Add("  RESPUESTAS NEGATIVAS  (400, 401, 403, 404)")
$salida.Add("=" * 76)

Registrar $salida "GET con anio no numerico" "GET" `
    ("/libros/antes-de-2000?anio=" + [uri]::EscapeDataString("1999'; DROP TABLE Libros;--")) $null $null 400

if ($tokenAdmin) {
    Registrar $salida "POST sin token" "POST" "/libros" `
        '{"titulo":"Sin autorizacion","autor_id":1,"anio_publicacion":1990}' $null 401

    Registrar $salida "POST con rol usuario (no admin)" "POST" "/libros" `
        '{"titulo":"Rol insuficiente","autor_id":1,"anio_publicacion":1990}' $tokenUser 403

    Registrar $salida "POST con autor_id inexistente" "POST" "/libros" `
        '{"titulo":"Autor fantasma","autor_id":999999,"anio_publicacion":1990}' $tokenAdmin 404

    Registrar $salida "POST con datos invalidos (titulo vacio, anio 1200)" "POST" "/libros" `
        '{"titulo":"","autor_id":1,"anio_publicacion":1200}' $tokenAdmin 400

    Registrar $salida "PUT a un prestamo inexistente" "PUT" "/prestamos/9999" `
        '{"fecha_devolucion":"2026-12-10"}' $tokenAdmin 404

    Registrar $salida "DELETE a un prestamo inexistente" "DELETE" "/prestamos/9999" $null $tokenAdmin 404
}

$salida.Add("")
$salida.Add("=" * 76)
$salida.Add("FIN")
$salida.Add("=" * 76)

$ruta = "F:\Proyectos\biblioteca_ferreras_entre\capturas\txt\11-respuestas.txt"
$limpio = $salida | ForEach-Object { SinAcentos $_ }
[System.IO.File]::WriteAllLines($ruta, $limpio, (New-Object System.Text.UTF8Encoding($false)))
$t = [System.IO.File]::ReadAllText($ruta, [System.Text.Encoding]::UTF8)
Write-Output ("lineas: " + $limpio.Count + " | no-ASCII: " + ($t.ToCharArray() | Where-Object { [int]$_ -gt 127 }).Count)
