-- =============================================
-- AGROSTOCK - PROCEDIMIENTOS DE CATALOGOS
-- Rama: feature/catalogos (Integrante 3)
-- Tablas: dbo.Producto, dbo.Ubicacion
--
-- Ejecutar en SSMS despues de aplicar las migraciones.
-- Es idempotente: usa CREATE OR ALTER.
--
-- Codigos de error (THROW):
--   Producto : 51001 nombre obligatorio
--              51002 nombre duplicado
--              51003 producto no existe
--              51004 producto con lotes asociados
--   Ubicacion: 52001 nombre obligatorio
--              52002 nombre duplicado
--              52003 ubicacion no existe
--              52004 ubicacion con lotes asociados
--
-- Los duplicados se comparan sin distinguir mayusculas
-- ni tildes (Modern_Spanish_CI_AI): "Cafe" = "Café".
-- =============================================

USE AgroStockDB;
GO

-- =============================================
-- PRODUCTO: LISTAR
-- =============================================

-- @Buscar filtra por nombre (opcional). Devuelve tambien
-- la cantidad de lotes y el stock total de cada producto.

CREATE OR ALTER PROCEDURE dbo.usp_Producto_Listar
    @Buscar NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @Buscar = NULLIF(LTRIM(RTRIM(@Buscar)), N'');

    SELECT
        p.IdProducto AS Id,
        p.Nombre,
        p.Descripcion,
        COUNT(l.IdLote) AS CantidadLotes,
        CAST(ISNULL(SUM(l.Stock), 0) AS DECIMAL(18,2)) AS StockTotal
    FROM dbo.Producto AS p
    LEFT JOIN dbo.Lote AS l
        ON l.IdProducto = p.IdProducto
    WHERE @Buscar IS NULL
       OR p.Nombre COLLATE Modern_Spanish_CI_AI
          LIKE N'%' + @Buscar + N'%' COLLATE Modern_Spanish_CI_AI
    GROUP BY p.IdProducto, p.Nombre, p.Descripcion
    ORDER BY p.Nombre, p.IdProducto;
END;
GO

-- =============================================
-- PRODUCTO: CREAR
-- =============================================

CREATE OR ALTER PROCEDURE dbo.usp_Producto_Crear
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @Nombre = LTRIM(RTRIM(@Nombre));
    SET @Descripcion = NULLIF(LTRIM(RTRIM(@Descripcion)), N'');

    IF NULLIF(@Nombre, N'') IS NULL
        THROW 51001, N'El nombre del producto es obligatorio.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Producto
        WHERE Nombre COLLATE Modern_Spanish_CI_AI
            = @Nombre COLLATE Modern_Spanish_CI_AI
    )
        THROW 51002, N'Ya existe un producto con ese nombre.', 1;

    INSERT INTO dbo.Producto (Nombre, Descripcion)
    VALUES (@Nombre, @Descripcion);
END;
GO

-- =============================================
-- PRODUCTO: EDITAR
-- =============================================

CREATE OR ALTER PROCEDURE dbo.usp_Producto_Editar
    @IdProducto INT,
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @Nombre = LTRIM(RTRIM(@Nombre));
    SET @Descripcion = NULLIF(LTRIM(RTRIM(@Descripcion)), N'');

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Producto
        WHERE IdProducto = @IdProducto
    )
        THROW 51003, N'El producto no existe.', 1;

    IF NULLIF(@Nombre, N'') IS NULL
        THROW 51001, N'El nombre del producto es obligatorio.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Producto
        WHERE Nombre COLLATE Modern_Spanish_CI_AI
            = @Nombre COLLATE Modern_Spanish_CI_AI
          AND IdProducto <> @IdProducto
    )
        THROW 51002, N'Ya existe un producto con ese nombre.', 1;

    UPDATE dbo.Producto
    SET
        Nombre = @Nombre,
        Descripcion = @Descripcion
    WHERE IdProducto = @IdProducto;
END;
GO

-- =============================================
-- PRODUCTO: ELIMINAR
-- Solo si no tiene lotes. La FK FK_Lote_Producto
-- se mantiene como segunda barrera (error 547).
-- =============================================

CREATE OR ALTER PROCEDURE dbo.usp_Producto_Eliminar
    @IdProducto INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Producto
        WHERE IdProducto = @IdProducto
    )
        THROW 51003, N'El producto no existe.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Lote
        WHERE IdProducto = @IdProducto
    )
        THROW 51004, N'El producto tiene lotes asociados.', 1;

    DELETE FROM dbo.Producto
    WHERE IdProducto = @IdProducto;
END;
GO

-- =============================================
-- UBICACION: LISTAR
-- =============================================

-- @Buscar filtra por nombre (opcional). Devuelve tambien
-- la cantidad de lotes y el stock total de cada ubicacion.

CREATE OR ALTER PROCEDURE dbo.usp_Ubicacion_Listar
    @Buscar NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @Buscar = NULLIF(LTRIM(RTRIM(@Buscar)), N'');

    SELECT
        u.IdUbicacion AS Id,
        u.Nombre,
        CAST(NULL AS NVARCHAR(250)) AS Descripcion,
        COUNT(l.IdLote) AS CantidadLotes,
        CAST(ISNULL(SUM(l.Stock), 0) AS DECIMAL(18,2)) AS StockTotal
    FROM dbo.Ubicacion AS u
    LEFT JOIN dbo.Lote AS l
        ON l.IdUbicacion = u.IdUbicacion
    WHERE @Buscar IS NULL
       OR u.Nombre COLLATE Modern_Spanish_CI_AI
          LIKE N'%' + @Buscar + N'%' COLLATE Modern_Spanish_CI_AI
    GROUP BY u.IdUbicacion, u.Nombre
    ORDER BY u.Nombre, u.IdUbicacion;
END;
GO

-- =============================================
-- UBICACION: CREAR
-- =============================================

CREATE OR ALTER PROCEDURE dbo.usp_Ubicacion_Crear
    @Nombre NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Nombre = LTRIM(RTRIM(@Nombre));

    IF NULLIF(@Nombre, N'') IS NULL
        THROW 52001, N'El nombre de la ubicación es obligatorio.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Ubicacion
        WHERE Nombre COLLATE Modern_Spanish_CI_AI
            = @Nombre COLLATE Modern_Spanish_CI_AI
    )
        THROW 52002, N'Ya existe una ubicación con ese nombre.', 1;

    INSERT INTO dbo.Ubicacion (Nombre)
    VALUES (@Nombre);
END;
GO

-- =============================================
-- UBICACION: EDITAR
-- =============================================

CREATE OR ALTER PROCEDURE dbo.usp_Ubicacion_Editar
    @IdUbicacion INT,
    @Nombre NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Nombre = LTRIM(RTRIM(@Nombre));

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Ubicacion
        WHERE IdUbicacion = @IdUbicacion
    )
        THROW 52003, N'La ubicación no existe.', 1;

    IF NULLIF(@Nombre, N'') IS NULL
        THROW 52001, N'El nombre de la ubicación es obligatorio.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Ubicacion
        WHERE Nombre COLLATE Modern_Spanish_CI_AI
            = @Nombre COLLATE Modern_Spanish_CI_AI
          AND IdUbicacion <> @IdUbicacion
    )
        THROW 52002, N'Ya existe una ubicación con ese nombre.', 1;

    UPDATE dbo.Ubicacion
    SET Nombre = @Nombre
    WHERE IdUbicacion = @IdUbicacion;
END;
GO

-- =============================================
-- UBICACION: ELIMINAR
-- Solo si no tiene lotes. La FK FK_Lote_Ubicacion
-- se mantiene como segunda barrera (error 547).
-- =============================================

CREATE OR ALTER PROCEDURE dbo.usp_Ubicacion_Eliminar
    @IdUbicacion INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Ubicacion
        WHERE IdUbicacion = @IdUbicacion
    )
        THROW 52003, N'La ubicación no existe.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Lote
        WHERE IdUbicacion = @IdUbicacion
    )
        THROW 52004, N'La ubicación tiene lotes asociados.', 1;

    DELETE FROM dbo.Ubicacion
    WHERE IdUbicacion = @IdUbicacion;
END;
GO
