
USE AgroStockDB;
GO

-- =============================================
-- PROCEDIMIENTO: REGISTRAR LOTE
-- =============================================

CREATE OR ALTER PROCEDURE dbo.usp_Lote_Crear
    @CodigoLote NVARCHAR(50),
    @IdProducto INT,
    @IdUbicacion INT,
    @FechaIngreso DATE,
    @UltimaFumigacion DATE,
    @Calidad NVARCHAR(20),
    @Estado CHAR(2),
    @Stock DECIMAL(12,2),
    @Comentarios NVARCHAR(250)
AS
BEGIN
    SET NOCOUNT ON;

    SET @CodigoLote = LTRIM(RTRIM(@CodigoLote));

    IF NULLIF(@CodigoLote, N'') IS NULL
        THROW 50001, N'El código del lote es obligatorio.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Lote
        WHERE CodigoLote = @CodigoLote
    )
        THROW 50002, N'El código del lote ya existe.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Producto
        WHERE IdProducto = @IdProducto
    )
        THROW 50003, N'El producto seleccionado no existe.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Ubicacion
        WHERE IdUbicacion = @IdUbicacion
    )
        THROW 50004, N'La ubicación seleccionada no existe.', 1;

    IF @Stock IS NULL OR @Stock < 0
        THROW 50005, N'El stock debe ser mayor o igual a cero.', 1;

    IF @Calidad IS NULL OR @Calidad NOT IN (N'Codex', N'Europa')
        THROW 50006, N'La calidad no es válida.', 1;

    IF @Estado IS NULL OR @Estado NOT IN ('MP', 'PT')
        THROW 50007, N'El estado no es válido.', 1;

    INSERT INTO dbo.Lote
    (
        CodigoLote,
        IdProducto,
        IdUbicacion,
        FechaIngreso,
        UltimaFumigacion,
        Calidad,
        Estado,
        Stock,
        Comentarios
    )
    VALUES
    (
        @CodigoLote,
        @IdProducto,
        @IdUbicacion,
        @FechaIngreso,
        @UltimaFumigacion,
        @Calidad,
        @Estado,
        @Stock,
        @Comentarios
    );
END;
GO

-- =============================================
-- PROCEDIMIENTO: EDITAR LOTE
-- =============================================

CREATE OR ALTER PROCEDURE dbo.usp_Lote_Editar
    @IdLote INT,
    @CodigoLote NVARCHAR(50),
    @IdProducto INT,
    @IdUbicacion INT,
    @FechaIngreso DATE,
    @UltimaFumigacion DATE,
    @Calidad NVARCHAR(20),
    @Estado CHAR(2),
    @Stock DECIMAL(12,2),
    @Comentarios NVARCHAR(250)
AS
BEGIN
    SET NOCOUNT ON;

    SET @CodigoLote = LTRIM(RTRIM(@CodigoLote));

    IF NULLIF(@CodigoLote, N'') IS NULL
        THROW 50001, N'El código del lote es obligatorio.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Lote
        WHERE CodigoLote = @CodigoLote
        AND IdLote <> @IdLote
    )
        THROW 50002, N'El código del lote ya existe.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Producto
        WHERE IdProducto = @IdProducto
    )
        THROW 50003, N'El producto seleccionado no existe.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Ubicacion
        WHERE IdUbicacion = @IdUbicacion
    )
        THROW 50004, N'La ubicación seleccionada no existe.', 1;

    IF @Stock IS NULL OR @Stock < 0
        THROW 50005, N'El stock debe ser mayor o igual a cero.', 1;

    IF @Calidad IS NULL OR @Calidad NOT IN (N'Codex', N'Europa')
        THROW 50006, N'La calidad no es válida.', 1;

    IF @Estado IS NULL OR @Estado NOT IN ('MP', 'PT')
        THROW 50007, N'El estado no es válido.', 1;

    UPDATE dbo.Lote
    SET
        CodigoLote = @CodigoLote,
        IdProducto = @IdProducto,
        IdUbicacion = @IdUbicacion,
        FechaIngreso = @FechaIngreso,
        UltimaFumigacion = @UltimaFumigacion,
        Calidad = @Calidad,
        Estado = @Estado,
        Stock = @Stock,
        Comentarios = @Comentarios
    WHERE IdLote = @IdLote;

    IF @@ROWCOUNT = 0
        THROW 50008, N'El lote no existe.', 1;
END;
GO

-- =============================================
-- PROCEDIMIENTO: ELIMINAR LOTE
-- =============================================

CREATE OR ALTER PROCEDURE dbo.usp_Lote_Eliminar
    @IdLote INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Lote
    WHERE IdLote = @IdLote;

    IF @@ROWCOUNT = 0
        THROW 50008, N'El lote no existe.', 1;
END;
GO
