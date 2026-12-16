-- =============================================
-- AGROSTOCK - PRUEBAS DE CATALOGOS Y REPORTES
-- Ejecutar en SSMS despues de Catalogos.sql.
-- Todo corre dentro de una transaccion que se
-- revierte al final: NO deja datos en la base.
-- =============================================

USE AgroStockDB;
GO

SET NOCOUNT ON;
BEGIN TRANSACTION;

-- 1. Crear validos (los espacios se recortan)
EXEC dbo.usp_Producto_Crear N'  Prueba Café  ', N'  descripción de prueba  ';
EXEC dbo.usp_Ubicacion_Crear N'  Prueba Almacén  ';

-- 2. Duplicados sin distinguir mayusculas ni tildes (esperado 51002 / 52002)
BEGIN TRY EXEC dbo.usp_Producto_Crear N'prueba cafe', NULL; END TRY
BEGIN CATCH PRINT CONCAT('Producto duplicado -> ', ERROR_NUMBER(), ' ', ERROR_MESSAGE()); END CATCH

BEGIN TRY EXEC dbo.usp_Ubicacion_Crear N'PRUEBA ALMACEN'; END TRY
BEGIN CATCH PRINT CONCAT('Ubicacion duplicada -> ', ERROR_NUMBER(), ' ', ERROR_MESSAGE()); END CATCH

-- 3. Nombre vacio (esperado 51001 / 52001)
BEGIN TRY EXEC dbo.usp_Producto_Crear N'   ', NULL; END TRY
BEGIN CATCH PRINT CONCAT('Producto vacio -> ', ERROR_NUMBER(), ' ', ERROR_MESSAGE()); END CATCH

BEGIN TRY EXEC dbo.usp_Ubicacion_Crear N''; END TRY
BEGIN CATCH PRINT CONCAT('Ubicacion vacia -> ', ERROR_NUMBER(), ' ', ERROR_MESSAGE()); END CATCH

-- 4. Registro inexistente (esperado 51003 / 52003)
BEGIN TRY EXEC dbo.usp_Producto_Editar -1, N'X', NULL; END TRY
BEGIN CATCH PRINT CONCAT('Producto inexistente -> ', ERROR_NUMBER(), ' ', ERROR_MESSAGE()); END CATCH

BEGIN TRY EXEC dbo.usp_Ubicacion_Eliminar -1; END TRY
BEGIN CATCH PRINT CONCAT('Ubicacion inexistente -> ', ERROR_NUMBER(), ' ', ERROR_MESSAGE()); END CATCH

-- 5. Eliminar catalogos con lotes (esperado 51004 / 52004)
DECLARE @IdProducto INT =
    (SELECT IdProducto FROM dbo.Producto WHERE Nombre = N'Prueba Café');
DECLARE @IdUbicacion INT =
    (SELECT IdUbicacion FROM dbo.Ubicacion WHERE Nombre = N'Prueba Almacén');

EXEC dbo.usp_Lote_Crear N'PRUEBA-LT-001', @IdProducto, @IdUbicacion,
    '2026-12-01', NULL, N'Codex', 'MP', 10.00, NULL;

BEGIN TRY EXEC dbo.usp_Producto_Eliminar @IdProducto; END TRY
BEGIN CATCH PRINT CONCAT('Producto con lotes -> ', ERROR_NUMBER(), ' ', ERROR_MESSAGE()); END CATCH

BEGIN TRY EXEC dbo.usp_Ubicacion_Eliminar @IdUbicacion; END TRY
BEGIN CATCH PRINT CONCAT('Ubicacion con lotes -> ', ERROR_NUMBER(), ' ', ERROR_MESSAGE()); END CATCH

-- 6. Editar y listar
EXEC dbo.usp_Producto_Editar @IdProducto, N'Prueba Café editado', N'nueva descripción';
EXEC dbo.usp_Producto_Listar @Buscar = N'prueba';
EXEC dbo.usp_Ubicacion_Listar @Buscar = N'prueba';

ROLLBACK TRANSACTION;
PRINT 'Pruebas terminadas. Cambios revertidos.';
GO

-- =============================================
-- VERIFICACION DE REPORTES (comparar con /Reportes)
-- Agregar WHERE para replicar los filtros elegidos.
-- =============================================

-- Stock por producto
SELECT p.Nombre AS Producto, COUNT(*) AS Lotes, SUM(l.Stock) AS Stock
FROM dbo.Lote AS l
JOIN dbo.Producto AS p ON p.IdProducto = l.IdProducto
-- WHERE l.Calidad = N'Codex' AND l.Estado = 'MP'
GROUP BY p.Nombre
ORDER BY Stock DESC, p.Nombre;

-- Stock por ubicacion
SELECT u.Nombre AS Ubicacion, COUNT(*) AS Lotes, SUM(l.Stock) AS Stock
FROM dbo.Lote AS l
JOIN dbo.Ubicacion AS u ON u.IdUbicacion = l.IdUbicacion
GROUP BY u.Nombre
ORDER BY Stock DESC, u.Nombre;

-- Stock por calidad
SELECT l.Calidad, COUNT(*) AS Lotes, SUM(l.Stock) AS Stock
FROM dbo.Lote AS l
GROUP BY l.Calidad
ORDER BY Stock DESC, l.Calidad;

-- Total general
SELECT COUNT(*) AS Lotes, ISNULL(SUM(Stock), 0) AS StockTotal
FROM dbo.Lote;
GO
