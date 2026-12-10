# Pruebas manuales de los endpoints.
# En PowerShell 5.1 no existe -SkipHttpErrorCheck, asi que se captura la
# WebException y de ahi se saca el codigo de estado y el cuerpo.
# La salida se acumula en una lista y se escribe al final en UTF-8 sin acentos,
# para que se vea bien en cualquier terminal.
Add-Type -AssemblyName System.Net.Http

$base = "http://localhost:5138"
$salida = New-Object System.Collections.Generic.List[string]

# Quita tildes y la ene de la salida para que la terminal no muestre caracteres raros
function SinAcentos($texto) {
    if ($null -eq $texto) { return $texto }
    $t = [string]$texto
    $t = $t -replace [char]0x00F1, "n" -replace [char]0x00D1, "N"
    $t = $t.Normalize([System.Text.NormalizationForm]::FormD)
    $sb = New-Object System.Text.StringBuilder
    foreach ($c in $t.ToCharArray()) {
        $cat = [System.Globalization.CharUnicodeInfo]::GetUnicodeCategory($c)
        if ($cat -ne [System.Globalization.UnicodeCategory]::NonSpacingMark) {
            [void]$sb.Append($c)
        }
    }
    return $sb.ToString().Normalize([System.Text.NormalizationForm]::FormC)
}

function Linea($texto) { $salida.Add((SinAcentos $texto)) }

function Peticion($metodo, $ruta, $json, $token) {
    $parametros = @{ Uri = $base + $ruta; Method = $metodo; ContentType = "application/json" }
    if ($null -ne $json) { $parametros.Body = [System.Text.Encoding]::UTF8.GetBytes($json) }
    if ($token) { $parametros.Headers = @{ Authorization = "Bearer $token" } }

    try {
        $r = Invoke-WebRequest @parametros -UseBasicParsing
        return @{ Codigo = [int]$r.StatusCode; Cuerpo = $r.Content }
    }
    catch {
        $resp = $_.Exception.Response
        if ($null -eq $resp) { return @{ Codigo = 0; Cuerpo = "SIN RESPUESTA: " + $_.Exception.Message } }
        $lector = New-Object System.IO.StreamReader($resp.GetResponseStream(), [System.Text.Encoding]::UTF8)
        $cuerpo = $lector.ReadToEnd(); $lector.Dispose()
        return @{ Codigo = [int]$resp.StatusCode; Cuerpo = $cuerpo }
    }
}

function Formatear($texto) {
    try { return ($texto | ConvertFrom-Json | ConvertTo-Json -Depth 8) }
    catch { return $texto }
}

function Probar($titulo, $metodo, $ruta, $json, $token) {
    $r = Peticion $metodo $ruta $json $token
    Linea ""
    Linea ("-" * 74)
    Linea ("  " + $titulo)
    Linea ("-" * 74)
    Linea ("HTTP " + $r.Codigo)
    if ($r.Cuerpo) { Linea (Formatear $r.Cuerpo) }
}

Linea "PRUEBAS DE ENDPOINTS - Biblioteca Ferreras API"
Linea ("Fecha: " + (Get-Date -Format "yyyy-MM-dd HH:mm:ss"))
Linea ("URL base: " + $base)

# ---------- Lecturas publicas ----------
Probar "GET /libros/antes-de-2000   (esperado 200)" "GET" "/libros/antes-de-2000" $null $null
Probar "GET /prestamos/no-devueltos   (esperado 200)" "GET" "/prestamos/no-devueltos" $null $null

# ---------- Login ----------
$rLogin = Peticion "POST" "/auth/login" '{"usuario":"admin","clave":"admin123"}' $null
Linea ""
Linea ("-" * 74)
Linea "  POST /auth/login con admin/admin123   (esperado 200)"
Linea ("-" * 74)
Linea ("HTTP " + $rLogin.Codigo)
Linea (Formatear $rLogin.Cuerpo)

$rLoginMala = Peticion "POST" "/auth/login" '{"usuario":"admin","clave":"clave-mala"}' $null
Linea ""
Linea ("-" * 74)
Linea "  POST /auth/login con clave incorrecta   (esperado 401)"
Linea ("-" * 74)
Linea ("HTTP " + $rLoginMala.Codigo)
Linea (Formatear $rLoginMala.Cuerpo)

$token = $null
try { $token = ($rLogin.Cuerpo | ConvertFrom-Json).token } catch {}

# ---------- Sin token ----------
Probar "POST /libros SIN TOKEN   (esperado 401)" "POST" "/libros" `
    '{"titulo":"Prueba","autor_id":1,"anio_publicacion":1999}' $null

# ---------- Con token de admin ----------
if ($token) {
    Probar "POST /libros con admin, autor_id=999 inexistente   (esperado 404)" "POST" "/libros" `
        '{"titulo":"Libro sin autor","autor_id":999,"anio_publicacion":1999}' $token

    Probar "POST /libros con admin, titulo vacio y anio 1200   (esperado 400)" "POST" "/libros" `
        '{"titulo":"","autor_id":1,"anio_publicacion":1200}' $token

    Probar "POST /libros con admin, caso valido   (esperado 201)" "POST" "/libros" `
        '{"titulo":"Libro de prueba tecnica","autor_id":1,"anio_publicacion":1995,"genero":"Novela"}' $token

    Probar "PUT /prestamos/9999 con admin, no existe   (esperado 404)" "PUT" "/prestamos/9999" `
        '{"fecha_devolucion":"2026-01-01"}' $token

    Probar "DELETE /prestamos/9999 con admin, no existe   (esperado 404)" "DELETE" "/prestamos/9999" $null $token
}

# ---------- Usuario normal sin permisos ----------
$rUser = Peticion "POST" "/auth/login" '{"usuario":"usuario","clave":"usuario123"}' $null
$tokenUser = $null
try { $tokenUser = ($rUser.Cuerpo | ConvertFrom-Json).token } catch {}
if ($tokenUser) {
    Probar "POST /libros con rol usuario (no admin)   (esperado 403)" "POST" "/libros" `
        '{"titulo":"No deberia poder","autor_id":1,"anio_publicacion":1999}' $tokenUser
}

# ---------- Extras ----------
Probar "GET /libros/populares?meses=6   (esperado 200)" "GET" "/libros/populares?meses=6" $null $null
Probar "GET /prestamos/estadisticas/genero   (esperado 200)" "GET" "/prestamos/estadisticas/genero" $null $null
Probar "GET /libros/buscar?genero=Novela&anioDesde=1900   (esperado 200)" "GET" `
    "/libros/buscar?genero=Novela&anioDesde=1900" $null $null

# ---------- Seguridad: inyeccion SQL en el query string ----------
Probar "GET /libros/antes-de-2000?anio=1999';DROP TABLE Libros;--   (esperado 400: rechazado)" "GET" `
    ("/libros/antes-de-2000?anio=" + [uri]::EscapeDataString("1999'; DROP TABLE Libros;--")) $null $null

Linea ""
Linea ("=" * 74)
Linea "FIN DE LAS PRUEBAS"
Linea ("=" * 74)

$ruta = "F:\Proyectos\biblioteca_ferreras_entre\capturas\txt\06-endpoints.txt"
[System.IO.File]::WriteAllLines($ruta, $salida, (New-Object System.Text.UTF8Encoding($false)))
Write-Output ("Pruebas guardadas en " + $ruta + " (" + $salida.Count + " lineas)")
