-- ---------------------------------------------------------------------------
-- Diagnostico de rendimiento (2/2): DESPUES del indice parcial.
--
--   psql -U postgres -d biblioteca_ferreras -f docs/diagnostico/03-despues-del-indice.sql
--
-- 1. Crea el indice con exactamente el mismo DDL que la migracion
--    OptimizarPrestamosNoDevueltos.
-- 2. Muestra el mismo EXPLAIN que en el script 01.
-- 3. Borra los 200.000 prestamos de prueba y deja la base como estaba.
-- ---------------------------------------------------------------------------

\echo '=== 1. Creacion del indice parcial (igual que la migracion) ==='
CREATE INDEX IF NOT EXISTS "IX_Prestamos_no_devueltos"
    ON "Prestamos" (fecha_devolucion, libro_id)
    INCLUDE (fecha_prestamo)
    WHERE fecha_devolucion IS NULL;

ANALYZE "Prestamos";

\echo ''
\echo '=== 2. Indices existentes en Prestamos ==='
SELECT indexname, indexdef
FROM pg_indexes
WHERE tablename = 'Prestamos';

\echo ''
\echo '=== 3. Tamano del indice parcial frente a la tabla ==='
SELECT pg_size_pretty(pg_relation_size('"IX_Prestamos_no_devueltos"'::regclass)) AS tamano_indice,
       pg_size_pretty(pg_relation_size('"Prestamos"'::regclass))               AS tamano_tabla;

\echo ''
\echo '=== 4. EXPLAIN (ANALYZE, BUFFERS) CON indice ==='
EXPLAIN (ANALYZE, BUFFERS, COSTS, TIMING)
SELECT a.autor_id, a.nombre, l.libro_id, l.titulo
FROM "Prestamos" AS p
INNER JOIN "Libros"  AS l ON p.libro_id = l.libro_id
INNER JOIN "Autores" AS a ON l.autor_id = a.autor_id
WHERE p.fecha_devolucion IS NULL;

\echo ''
\echo '=== 5. Limpieza: se borran los prestamos de prueba ==='
DELETE FROM "Prestamos" WHERE prestamo_id > 12;
ANALYZE "Prestamos";

SELECT count(*) AS prestamos_restantes FROM "Prestamos";
