-- ---------------------------------------------------------------------------
-- Diagnostico de rendimiento (1/2): ANTES del indice parcial.
--
--   psql -U postgres -d biblioteca_ferreras -f docs/diagnostico/01-antes-del-indice.sql
--
-- 1. Deja la tabla solo con los 12 prestamos del seed.
-- 2. Borra el indice parcial (si existe) para medir el caso sin indice.
-- 3. Carga 200.000 prestamos de prueba, de los cuales un 10% NO estan
--    devueltos. Es una proporcion realista: el filtro IS NULL es selectivo,
--    que es justo lo que aprovecha un indice parcial.
-- 4. Muestra el EXPLAIN (ANALYZE, BUFFERS) de la consulta del endpoint.
-- ---------------------------------------------------------------------------

\echo '=== 1. Limpieza y carga de datos de prueba ==='
DELETE FROM "Prestamos" WHERE prestamo_id > 12;

INSERT INTO "Prestamos" (libro_id, fecha_prestamo, fecha_devolucion)
SELECT
    1 + (g % 15)::int,                                   -- reparte entre los 15 libros
    now() - (g % 900) * interval '1 day',
    CASE WHEN g % 10 = 0 THEN NULL                       -- 10% sin devolver
         ELSE now() - (g % 900) * interval '1 day' + 7 * interval '1 day'
    END
FROM generate_series(1, 200000) AS g;

\echo ''
\echo '=== 2. Borrado del indice parcial (estado SIN indice) ==='
DROP INDEX IF EXISTS "IX_Prestamos_no_devueltos";

ANALYZE "Prestamos";

SELECT count(*) AS total_prestamos,
       count(*) FILTER (WHERE fecha_devolucion IS NULL) AS no_devueltos
FROM "Prestamos";

\echo ''
\echo '=== 3. Indices existentes en Prestamos ==='
SELECT indexname, indexdef
FROM pg_indexes
WHERE tablename = 'Prestamos';

\echo ''
\echo '=== 4. EXPLAIN (ANALYZE, BUFFERS) SIN indice ==='
EXPLAIN (ANALYZE, BUFFERS, COSTS, TIMING)
SELECT a.autor_id, a.nombre, l.libro_id, l.titulo
FROM "Prestamos" AS p
INNER JOIN "Libros"  AS l ON p.libro_id = l.libro_id
INNER JOIN "Autores" AS a ON l.autor_id = a.autor_id
WHERE p.fecha_devolucion IS NULL;
