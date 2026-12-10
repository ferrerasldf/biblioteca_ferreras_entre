# Optimización de GET /prestamos/no-devueltos

## La consulta

```sql
SELECT a.autor_id, a.nombre, l.libro_id, l.titulo
FROM "Prestamos" AS p
INNER JOIN "Libros"  AS l ON p.libro_id = l.libro_id
INNER JOIN "Autores" AS a ON l.autor_id = a.autor_id
WHERE p.fecha_devolucion IS NULL;
```

EF Core genera exactamente esto (sin N+1, un solo `SELECT` con proyección).

## Por qué un índice parcial (filtrado)

El filtro es `fecha_devolucion IS NULL`. Hay dos formas de indexar eso:

| Opción | Problema |
|---|---|
| `INDEX (fecha_devolucion)` normal | Indexa las 200.000 filas, incluidas las 180.000 que no interesan. Hay que recorrer todo el índice y luego descartar. |
| `INDEX (...) WHERE fecha_devolucion IS NULL` | El índice solo contiene las 20.000 filas que la consulta pide. Es ~36 veces más pequeño. |

Se añade `INCLUDE (fecha_prestamo)` para que el filtro se resuelva leyendo
únicamente el índice, sin volver a la tabla.

**DDL final** (idéntico en la migración y en `docs/diagnostico/03-*.sql`):

```sql
CREATE INDEX "IX_Prestamos_no_devueltos"
    ON "Prestamos" (fecha_devolucion, libro_id)
    INCLUDE (fecha_prestamo)
    WHERE fecha_devolucion IS NULL;
```

`fecha_devolucion` va primero porque es la columna que filtra; `libro_id` después
porque es la que se necesita para el `JOIN` con `Libros`.

## Medición

Entorno: PostgreSQL 18.6, 200.000 préstamos de prueba, 20.005 sin devolver (10%).
Scripts: `docs/diagnostico/01-antes-del-indice.sql` y `03-despues-del-indice.sql`.
Capturas: `capturas/07-indice-antes.png` y `capturas/08-indice-despues.png`.

| Métrica | Sin índice | Con índice | Mejora |
|---|---|---|---|
| Plan | `Seq Scan` | `Bitmap Index Scan on IX_Prestamos_no_devueltos` | — |
| Buffers leídos | 3.712 | 1.361 | **-63%** |
| Tiempo de ejecución | 20,13 ms | 11,29 ms | **-44%** |
| Filas descartadas por filtro | 180.007 | 0 | **-100%** |
| Tamaño | — | 808 kB (la tabla pesa 29 MB) | — |

### Plan sin índice

```
Seq Scan on "Prestamos" p  (actual time=0.004..13.455 rows=20005.00 loops=1)
      Filter: (fecha_devolucion IS NULL)
      Rows Removed by Filter: 180007
      Buffers: shared hit=3712
Execution Time: 20.134 ms
```

### Plan con índice

```
Bitmap Heap Scan on "Prestamos" p  (actual time=1.664..4.200 rows=20005.00 loops=1)
      Recheck Cond: (fecha_devolucion IS NULL)
      ->  Bitmap Index Scan on "IX_Prestamos_no_devueltos"
            Index Searches: 1
            Buffers: shared read=100
Execution Time: 11.291 ms
```

## Por qué no un `Index Only Scan`

Con `INCLUDE (fecha_prestamo)` el plan *podría* salir como `Index Only Scan`, y
de hecho lo hace cuando el resultado es pequeño. Aquí PostgreSQL eligió
`Bitmap Heap Scan` porque el filtro matchea el 10% de la tabla: recorrer el
índice y luego hacer heap fetch de 12.59 bloques sale más barato que leer los
20.000 punteros. El planner elige bien; forzar un plan no compensa.

## Otros índices del modelo

- `IX_Libros_genero_anio_publicacion` sobre `(genero, anio_publicacion)`:
  sirve al extra de consulta combinada por género, año y autor.
- `IX_Prestamos_libro_id` y `IX_Libros_autor_id`: los crea EF Core por ser claves
  foráneas. Sin ellos, cada `JOIN` y cada borrado con `RESTRICT` haría un
  `Seq Scan`.
- `Autores.nombre` único: evita autores duplicados por error.

## Cómo reproducir la medición

```bash
psql -U postgres -d biblioteca_ferreras -f docs/diagnostico/01-antes-del-indice.sql
psql -U postgres -d biblioteca_ferreras -f docs/diagnostico/03-despues-del-indice.sql
```

El script 03 deja la base como estaba (borra los 200.000 préstamos de prueba).
