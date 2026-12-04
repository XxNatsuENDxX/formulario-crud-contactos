-- ============================================================================
-- Esquema de Base de Datos SQLite - Agenda de Contactos y Clientes
-- ============================================================================
-- Este archivo documenta la estructura de la tabla principal y ejemplos de
-- las sentencias SQL utilizadas para las cuatro operaciones CRUD:
--   1. Insertar registros (INSERT)
--   2. Consultar registros (SELECT)
--   3. Modificar registros (UPDATE)
--   4. Borrar registros (DELETE)
-- ============================================================================

CREATE TABLE IF NOT EXISTS Contactos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT NOT NULL,
    Telefono TEXT NOT NULL,
    Correo TEXT NOT NULL UNIQUE COLLATE NOCASE,
    Direccion TEXT NOT NULL DEFAULT '',
    Empresa TEXT NOT NULL DEFAULT '',
    FechaCreacion TEXT NOT NULL,
    FechaActualizacion TEXT NOT NULL
);

-- ============================================================================
-- Ejemplos de Operaciones CRUD
-- ============================================================================

-- 1. INSERTAR un nuevo contacto
-- INSERT INTO Contactos (Nombre, Telefono, Correo, Direccion, Empresa, FechaCreacion, FechaActualizacion)
-- VALUES ('María Fernanda Pérez', '809-555-0142', 'maria.perez@ejemplo.com', 'Av. Abraham Lincoln #45, Santo Domingo', 'TechSoluciones RD', '2026-12-04T18:30:00Z', '2026-12-04T18:30:00Z');

-- 2. CONSULTAR todos los registros o filtrar por término de búsqueda
-- SELECT Id, Nombre, Telefono, Correo, Direccion, Empresa, FechaCreacion, FechaActualizacion
-- FROM Contactos
-- ORDER BY Id DESC;
--
-- SELECT Id, Nombre, Telefono, Correo, Direccion, Empresa, FechaCreacion, FechaActualizacion
-- FROM Contactos
-- WHERE CAST(Id AS TEXT) LIKE '%María%'
--    OR Nombre LIKE '%María%'
--    OR Telefono LIKE '%María%'
--    OR Correo LIKE '%María%'
--    OR Direccion LIKE '%María%'
--    OR Empresa LIKE '%María%'
-- ORDER BY Id DESC;

-- 3. MODIFICAR un registro existente por su Id
-- UPDATE Contactos
-- SET Nombre = 'María Fernanda Pérez',
--     Telefono = '809-555-0199',
--     Correo = 'maria.perez@ejemplo.com',
--     Direccion = 'Calle El Conde #120, Zona Colonial',
--     Empresa = 'TechSoluciones RD',
--     FechaActualizacion = '2026-12-04T18:45:00Z'
-- WHERE Id = 1;

-- 4. BORRAR un registro por su Id
-- DELETE FROM Contactos WHERE Id = 1;
