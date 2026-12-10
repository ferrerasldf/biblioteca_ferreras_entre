# Biblioteca Ferreras API

API en .NET 10 + PostgreSQL para una librería. CRUD sobre **Autores**, **Libros** y **Préstamos**,
con JWT, índices optimizados y pruebas unitarias.

| Framework     | ASP.NET Core 10 (Web API + controllers) |
| ORM           | Entity Framework Core 10 + Npgsql       |
| Base de datos | PostgreSQL 18                           |
| Auth          | JWT con roles `admin` / `usuario`       |
| Tests         | xUnit 2.9 + WebApplicationFactory       |
| Documentación | Swagger (Swashbuckle 11, OpenAPI 3.1)        |

---

## Cómo ejecutarlo

### 1. Base de datos

```bash
psql -U postgres -c "CREATE DATABASE biblioteca_ferreras;"
```

### 2. Secretos

La cadena de conexión y la clave JWT **no están en el repositorio**. Se guardan
en User Secrets:

```bash
cd src/BibliotecaFerreras.API

dotnet user-secrets set "ConnectionStrings:Biblioteca" \
  "Host=localhost;Port=5432;Database=biblioteca_ferreras;Username=postgres;Password=TU_PASSWORD"

dotnet user-secrets set "Jwt:Clave" \
  "una-clave-de-al-menos-32-caracteres-para-firmar-el-token"
```

La clave tiene que tener 32 caracteres o más; si no, la API arranca con un error
explícito que te dice qué comando ejecutar.

### 3. Migraciones

```bash
dotnet ef database update \
  --project src/BibliotecaFerreras.Infrastructure \
  --startup-project src/BibliotecaFerreras.API
```

Al arrancar también se aplican las migraciones pendientes y se cargan los datos
de prueba (6 autores, 15 libros, 12 préstamos) **solo si las tablas están vacías**.

### 4. Arrancar

```bash
dotnet run --project src/BibliotecaFerreras.API
```

- Portada: <http://localhost:5138/> (indica que está implementada la v1)
- Swagger: <http://localhost:5138/swagger>
- OpenAPI: <http://localhost:5138/swagger/v1/swagger.json>

---

## Cómo generar el JWT

```bash
curl -X POST http://localhost:5138/auth/login \
  -H "Content-Type: application/json" \
  -d '{"usuario":"admin","clave":"admin123"}'
```

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "rol": "admin",
  "expira_en_minutos": 60
}
```

| Usuario    | Clave       | Rol                      |
|-----------|--------------|--------------------------|
| `admin`   | `admin123`   | `admin` → puede escribir |
| `usuario` | `usuario123` | `usuario` → solo lectura |

Para usarlo, añade la cabecera:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

---

## Arquitectura

```
Controller  →  Servicio  →  IBaseRepository<T>  →  EF Core  →  PostgreSQL
   │              │                │
   │              │                └── interfaces en Domain (el contrato)
   │              └── reglas de negocio y validaciones
   └── HTTP: códigos de estado, DTOs, atributos de autorización
```

| Proyecto                            | Contiene                                          | Dependencias                |
|-------------------------------------|---------------------------------------------------|-----------------------------|
| `BibliotecaFerreras.Domain`         | Entidades, `IBaseRepository<T>`, DTOs de consulta | ninguna                     |
| `BibliotecaFerreras.Application`    | Servicios, DTOs de entrada/salida, `Resultado<T>` | Domain                      |
| `BibliotecaFerreras.Infrastructure` | `DbContext`, repositorios, migraciones, seed      | Domain                      |
| `BibliotecaFerreras.API`            | Controllers, JWT, Swagger, configuración          | Application, Infrastructure |
| `BibliotecaFerreras.Tests`          | Pruebas xUnit                                     | API                         |

### Por qué `IBaseRepository<T>`

```csharp
public interface IBaseRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<bool> ExistsAsync(int id);
    Task SaveChangesAsync();
}
```

Tres razones, en orden de importancia:

1. **Se puede testear sin base de datos.** Los servicios dependen de la interfaz,
   no de EF Core. En un test se sustituye por un doble y no hace falta PostgreSQL.
2. **Cada repositorio concreto solo añade lo suyo.** `LibroRepository` implementa
   `GetAntesDeAnioAsync`; el CRUD genérico ya está escrito una sola vez en
   `BaseRepository<T>`.
3. **La infraestructura es sustituible.** Si mañana hay que pasar a otro ORM, se
   reimplementa `BaseRepository` y ningún servicio se entera.

`SaveChangesAsync` está en la interfaz y no en la clase concreta a propósito: el
servicio decide cuándo se persiste, el repositorio no.

---

## Estructura de la base de datos

```
Autores (autor_id PK, nombre NOT NULL, nacionalidad NOT NULL)
   │
   └──< Libros (libro_id PK, titulo NOT NULL, autor_id FK, anio_publicacion NOT NULL, genero NULL)
              │
              └──< Prestamos (prestamo_id PK, libro_id FK, fecha_prestamo NOT NULL, fecha_devolucion NULL)
```

Los nombres de columna coinciden con el enunciado (`autor_id`, `anio_publicacion`,
`fecha_devolucion`, ...). El mapeo está en `BibliotecaContext` con Fluent API.

Las claves foráneas usan `DeleteBehavior.Restrict`: no se borra en cascada, para
que no desaparezcan libros o préstamos sin que el código lo decida.

---

## Endpoints

| Método | Ruta                                                | Auth        | Códigos                 |
|--------|-----------------------------------------------------|-------------|-------------------------|
| GET    | `/`                                                 | libre       | 200 (HTML, portada)     |
| GET    | `/libros/antes-de-2000?anio=2000`                   | libre       | 200, 400, 500           |
| GET    | `/prestamos/no-devueltos`                           | libre       | 200, 500                |
| POST   | `/libros`                                           | JWT `admin` | 201, 400, 401, 403, 404 |
| PUT    | `/prestamos/{id}`                                   | JWT `admin` | 200, 400, 401, 403, 404 |
| DELETE | `/prestamos/{id}`                                   | JWT `admin` | 200, 400, 401, 403, 404 |
| POST   | `/auth/login`                                       | libre       | 200, 400, 401           |
| GET    | `/libros/populares?meses=6`                         | libre       | 200, 400                |
| GET    | `/libros/buscar?anioDesde&anioHasta&genero&autorId` | libre       | 200, 400                |
| GET    | `/prestamos/estadisticas/genero`                    | libre       | 200                     |

Los tres últimos son los extras del enunciado.

### Ejemplos

```bash
# Libros anteriores a 2000
curl http://localhost:5138/libros/antes-de-2000

# Préstamos sin devolver (autor + libro en una sola consulta)
curl http://localhost:5138/prestamos/no-devueltos

# Crear libro (requiere token de admin)
curl -X POST http://localhost:5138/libros \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Rayuela","autor_id":3,"anio_publicacion":1963,"genero":"Novela"}'

# Devolver un préstamo
curl -X PUT http://localhost:5138/prestamos/1 \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"fecha_devolucion":"2026-12-10"}'
```

---

## Seguridad

**JWT.** `POST /auth/login` firma un token con `HMAC-SHA256` y los claims
`sub`, `role` y `jti`. Caduca en 60 minutos (`Jwt:DuracionMinutos`).

**Roles.** Los tres endpoints de escritura llevan
`[Authorize(Roles = "admin")]`. Un usuario normal recibe **403**, no 401: ya está
identificado, simplemente no tiene permiso.

**Validación de entrada.** Los DTOs llevan `DataAnnotations` (`[Required]`,
`[StringLength]`, `[Range]`). Si el modelo llega inválido, `[ApiController]`
devuelve **400** con `ProblemDetails` y el campo que falla, sin llegar a la base.

**SQL Injection.** No hay concatenación de cadenas en ninguna consulta: todo pasa
por LINQ y EF Core, que parametriza. La prueba está en la captura 06b, donde un
`?anio=1999'; DROP TABLE Libros;--` devuelve **400** (el parámetro no es un
entero) y la tabla sigue intacta.

**Excepciones.** `app.UseExceptionHandler()` convierte cualquier error no
controlado en **500** con `ProblemDetails`, sin filtrar el stack trace.

**Secretos.** `appsettings.Development.json` y User Secrets están en `.gitignore`.

---

## Optimización

`GET /prestamos/no-devueltos` filtra por `fecha_devolucion IS NULL`. Con un
índice normal, PostgreSQL recorre las 200.000 claves y descarta después. Con un
**índice parcial** el índice solo contiene las filas que interesan.

```sql
CREATE INDEX "IX_Prestamos_no_devueltos"
    ON "Prestamos" (fecha_devolucion, libro_id)
    INCLUDE (fecha_prestamo)
    WHERE fecha_devolucion IS NULL;
```

Medido con `EXPLAIN (ANALYZE, BUFFERS)` sobre 200.000 préstamos (20.005 sin devolver):

| | Sin índice | Con índice |
|---|---|---|
| Plan | `Seq Scan` | `Bitmap Index Scan` |
| Buffers leídos | 3.712 | 1.361 (**-63%**) |
| Tiempo | 20,13 ms | 11,29 ms (**-44%**) |

Detalle y scripts en [`docs/optimizacion-indice.md`](docs/optimizacion-indice.md).

---

## Tests

```bash
dotnet test
```

**18 pruebas, 0 fallos.** Corren contra `biblioteca_ferreras_test`, una base
aparte creada por el propio test, así que nunca tocan los datos de la demo.

| Grupo                        | Cubre                                                                                                                                               |
|------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------|
| `LibrosAntesDe2000Tests` (6) | 200 con datos, ningún año superado, campos exactos, lista vacía, año no numérico → 400, orden ascendente                                            |
| `LibrosPostTests` (9)        | 201 con token, lectura posterior, autor inexistente → 404, 3 validaciones → 400 con el campo, sin token → 401, rol usuario → 403, token falso → 401 |
| `PrestamosPutTests` (3)      | 200 con fecha válida, 400 si la fecha es anterior al préstamo, 404 si el préstamo no existe                                                          |

`PrestamosPutTests` cubre un fallo real que apareció al generar las capturas:
Npgsql rechaza un `DateTime` con `Kind=Unspecified` en una columna `timestamptz`,
así que el servicio normaliza la fecha a UTC antes de escribir.

---

## Decisiones de diseño

**Patrón capas.** Controller → Servicio → Repositorio. La regla es que la
dependencia siempre apunta hacia dentro: Domain no sabe nada de Infrastructure.

**`Resultado<T>` en vez de excepciones.** Un autor inexistente no es un error del
sistema, es un caso normal de negocio. Devolver `Resultado.Fallo(mensaje, 404)`
hace que el flujo sea lineal y que ningún 400 termine en 500.

**Snake_case en el JSON.** `SnakeCaseLower` global para que la respuesta use los
mismos nombres que el enunciado (`libro_id`, `anio_publicacion`).

**`GroupBy` por clave foránea.** EF Core no sabe traducir un `GroupBy` sobre un
`Join` con navegación. En `GetPopularesAsync` y `GetConteoPorGeneroAsync` se
agrupa por `libro_id` y se resuelven títulos/géneros en una segunda consulta de
como mucho 10 filas.

**Migración a mano para el índice.** El índice parcial se crea con
`migrationBuilder.Sql(...)` porque Fluent API no expone `INCLUDE` ni
`WHERE` parcial. `Down` lo elimina, así que `dotnet ef database update --rollback`
funciona.

**JWT con lectura diferida.** La validación se configura con
`services.Configure<JwtBearerOptions>("Bearer", ...)` y dentro del lambda se lee
`configuration.GetSection("Jwt")`. Como el lambda se ejecuta en la primera
petición y no al arrancar, el generador y el validador leen la misma clave aunque
se añadan fuentes de configuración después (que es lo que hace
`WebApplicationFactory` en los tests). Se usa la sobrecarga **con nombre** porque
sin ella `OptionsFactory` ignora la configuración al no coincidir con el esquema
`Bearer`.

**Errores con ProblemDetails.** Los 400/404 propios devuelven
`Problem(title, detail, statusCode)` en vez de un objeto anónimo, para que la
respuesta coincida con lo que declara Swagger.

**`EF.IsDesignTime` en el arranque.** El bloque que migra y siembra va envuelto
en `if (!EF.IsDesignTime)`. Sin esa guarda, `dotnet ef migrations add` ejecutaría
`MigrateAsync` mientras diseña el esquema: EF Core lo desaconseja expresamente
porque las herramientas de diseño ya se encargan de aplicar el esquema.

---

## Capturas

| Archivo | Muestra |
|---|---|
| `capturas/01-migracion-creada.png` | `dotnet ef migrations add InitialCreate` |
| `capturas/02-database-update.png` | `dotnet ef database update` |
| `capturas/03-estructura-tablas.png` | Columnas reales en PostgreSQL |
| `capturas/04-build.png` | Build sin errores ni avisos |
| `capturas/05-git-commit.png` | Historial de commits |
| `capturas/06a-*.png`, `06b-*.png` | Las 15 pruebas de endpoints |
| `capturas/07-indice-antes.png` | `EXPLAIN` sin índice |
| `capturas/08-indice-despues.png` | `EXPLAIN` con índice |
| `capturas/09-tests.png` | `dotnet test` en verde (18 pruebas) |
| `capturas/10-swagger.png` | Endpoints, códigos y candado JWT |
| `capturas/11-respuestas_*.png` | Respuestas reales agrupadas en positivas y negativas |
| `capturas/12-swagger-ui.png` | Swagger UI completo con tags y descriptions |
| `capturas/13-swagger-authorize.png` | Diálogo Authorize con el token pegado |
| `capturas/14-arquitectura-codigo.png` | Solución, árbol de carpetas por capas y dependencias |
| `capturas/15-patron-repository.png` | Patrones: `IBaseRepository<T>`, `Resultado<T>` y por qué |
| `capturas/sw-01 … sw-13` | Cada endpoint ejecutado desde Swagger con su código: 200, 201, 400, 401, 403 y 404 |

Las `sw-*` están hechas contra la UI original (sin tocar el DOM): se abre el
endpoint, se pulsa *Try it out* → *Execute* y se captura la respuesta real.

Los `.txt` de cada captura están en `capturas/txt/` por si se quieren regenerar:

```powershell
powershell -File tools/GenerarCaptura.ps1 -Entrada capturas/txt/04-build.txt `
  -Salida capturas/04-build.png -Titulo "dotnet build"
```
