USE [Calculadora];
GO

-- CREAR: guarda la conversión y devuelve el ID generado.
CREATE PROCEDURE dbo.sp_InsertarHistorialConversion
    @TipoOperacion VARCHAR(100),
    @ValorEntrada VARCHAR(64),
    @ValorSalida VARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.HistorialConversiones (
        TipoOperacion, ValorEntrada, ValorSalida
    )
    OUTPUT INSERTED.ID
    VALUES (@TipoOperacion, @ValorEntrada, @ValorSalida);
END;
GO

-- LEER: lista las conversiones de la más reciente a la más antigua.
CREATE PROCEDURE dbo.sp_ObtenerHistorialConversiones
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ID, TipoOperacion, ValorEntrada, ValorSalida,
           fecha_creacion, usuario_creacion, fecha_modificacion,
           usuario_modificacion, FechaRegistro
    FROM dbo.HistorialConversiones
    ORDER BY ID DESC;
END;
GO

-- LEER: busca una conversión por su ID.
CREATE PROCEDURE dbo.sp_ObtenerHistorialConversionPorIdentificador
    @Identificador INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ID, TipoOperacion, ValorEntrada, ValorSalida,
           fecha_creacion, usuario_creacion, fecha_modificacion,
           usuario_modificacion, FechaRegistro
    FROM dbo.HistorialConversiones
    WHERE ID = @Identificador;
END;
GO

-- ACTUALIZAR: modifica la conversión y registra la fecha y el usuario.
CREATE PROCEDURE dbo.sp_ActualizarHistorialConversion
    @Identificador INT,
    @TipoOperacion VARCHAR(100),
    @ValorEntrada VARCHAR(64),
    @ValorSalida VARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.HistorialConversiones
    SET TipoOperacion = @TipoOperacion,
        ValorEntrada = @ValorEntrada,
        ValorSalida = @ValorSalida,
        fecha_modificacion = SYSDATETIME(),
        usuario_modificacion = ORIGINAL_LOGIN()
    WHERE ID = @Identificador;

    SELECT @@ROWCOUNT AS filas_actualizadas;
END;
GO

-- ELIMINAR: borra la conversión e indica cuántas filas eliminó.
CREATE PROCEDURE dbo.sp_EliminarHistorialConversion
    @Identificador INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.HistorialConversiones
    WHERE ID = @Identificador;

    SELECT @@ROWCOUNT AS filas_eliminadas;
END;
GO