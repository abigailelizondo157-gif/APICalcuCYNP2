USE master;
GO

IF DB_ID('Calculadora') IS NULL
BEGIN
    CREATE DATABASE Calculadora;
END;
GO

USE Calculadora;
GO

DROP FUNCTION IF EXISTS
    dbo.fn_BinToHex, dbo.fn_HexToBin, dbo.fn_BinToOctal, dbo.fn_OctalToBin,
    dbo.fn_DecimalToBin, dbo.fn_BinToDecimal, dbo.fn_DecimalToOctal,
    dbo.fn_OctalToDecimal, dbo.fn_DecimalToHex, dbo.fn_HexToDecimal;
GO

DROP PROCEDURE IF EXISTS dbo.sp_InsertarHistorialConversion;
GO

IF OBJECT_ID('dbo.HistorialConversiones', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HistorialConversiones
    (
        id                   INT IDENTITY(1,1) NOT NULL,
        tipo_operacion       VARCHAR(100)      NOT NULL,
        valor_entrada        VARCHAR(64)       NOT NULL,
        valor_salida         VARCHAR(64)       NOT NULL,
        fecha_registro       DATETIME          NOT NULL CONSTRAINT DF_HistorialConversiones_fecha_registro DEFAULT GETDATE(),
        fecha_creacion       DATETIME          NOT NULL CONSTRAINT DF_HistorialConversiones_fecha_creacion DEFAULT GETDATE(),
        usuario_creacion     VARCHAR(50)       NOT NULL CONSTRAINT DF_HistorialConversiones_usuario_creacion DEFAULT 'Sistema',
        fecha_modificacion   DATETIME          NULL,
        usuario_modificacion VARCHAR(50)       NULL,
        CONSTRAINT PK_HistorialConversiones PRIMARY KEY (id)
    );
END;
GO

IF COL_LENGTH('dbo.HistorialConversiones', 'fecha_registro') IS NULL
    ALTER TABLE dbo.HistorialConversiones
        ADD fecha_registro DATETIME NOT NULL
            CONSTRAINT DF_HistorialConversiones_fecha_registro DEFAULT GETDATE();
GO

IF COL_LENGTH('dbo.HistorialConversiones', 'fecha_creacion') IS NULL
    ALTER TABLE dbo.HistorialConversiones
        ADD fecha_creacion DATETIME NOT NULL
            CONSTRAINT DF_HistorialConversiones_fecha_creacion DEFAULT GETDATE();
GO

IF COL_LENGTH('dbo.HistorialConversiones', 'usuario_creacion') IS NULL
    ALTER TABLE dbo.HistorialConversiones
        ADD usuario_creacion VARCHAR(50) NOT NULL
            CONSTRAINT DF_HistorialConversiones_usuario_creacion DEFAULT 'Sistema';
GO

IF COL_LENGTH('dbo.HistorialConversiones', 'fecha_modificacion') IS NULL
    ALTER TABLE dbo.HistorialConversiones
        ADD fecha_modificacion DATETIME NULL;
GO

IF COL_LENGTH('dbo.HistorialConversiones', 'usuario_modificacion') IS NULL
    ALTER TABLE dbo.HistorialConversiones
        ADD usuario_modificacion VARCHAR(50) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'idx_tipo_operacion'
                 AND object_id = OBJECT_ID('dbo.HistorialConversiones'))
    CREATE INDEX idx_tipo_operacion ON dbo.HistorialConversiones (tipo_operacion);
GO

IF OBJECT_ID('dbo.BitacoraErrores', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.BitacoraErrores
    (
        id                   INT IDENTITY(1,1) NOT NULL,
        origen               VARCHAR(150)      NOT NULL,
        numero_error         INT               NULL,
        severidad            INT               NULL,
        estado               INT               NULL,
        linea                INT               NULL,
        mensaje              NVARCHAR(4000)    NOT NULL,
        fecha_creacion       DATETIME          NOT NULL CONSTRAINT DF_BitacoraErrores_fecha_creacion DEFAULT GETDATE(),
        usuario_creacion     VARCHAR(50)       NOT NULL CONSTRAINT DF_BitacoraErrores_usuario_creacion DEFAULT 'Sistema',
        fecha_modificacion   DATETIME          NULL,
        usuario_modificacion VARCHAR(50)       NULL,
        CONSTRAINT PK_BitacoraErrores PRIMARY KEY (id)
    );
END;
GO

IF COL_LENGTH('dbo.BitacoraErrores', 'fecha_modificacion') IS NULL
    ALTER TABLE dbo.BitacoraErrores ADD fecha_modificacion DATETIME NULL;
GO

IF COL_LENGTH('dbo.BitacoraErrores', 'usuario_modificacion') IS NULL
    ALTER TABLE dbo.BitacoraErrores ADD usuario_modificacion VARCHAR(50) NULL;
GO

CREATE OR ALTER FUNCTION dbo.fn_DecimalABinario (@ValorDecimal VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Valor   VARCHAR(64) = LTRIM(RTRIM(@ValorDecimal));
    DECLARE @Numero  BIGINT;
    DECLARE @Binario VARCHAR(64) = '';

    IF @Valor IS NULL OR @Valor = '' OR @Valor LIKE '%[^0-9]%'
        RETURN NULL;

    SET @Numero = TRY_CAST(@Valor AS BIGINT);
    IF @Numero IS NULL
        RETURN NULL;

    IF @Numero = 0
        RETURN '0';

    WHILE @Numero > 0
    BEGIN
        SET @Binario = CAST(@Numero % 2 AS VARCHAR(1)) + @Binario;
        SET @Numero  = @Numero / 2;
    END;

    RETURN @Binario;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_BinarioADecimal (@Binario VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Valor     VARCHAR(64) = LTRIM(RTRIM(@Binario));
    DECLARE @Resultado BIGINT = 0;
    DECLARE @Posicion  INT = 1;
    DECLARE @Longitud  INT;

    IF @Valor IS NULL OR @Valor = '' OR @Valor LIKE '%[^01]%' OR LEN(@Valor) > 63
        RETURN NULL;

    SET @Longitud = LEN(@Valor);

    WHILE @Posicion <= @Longitud
    BEGIN
        SET @Resultado = @Resultado * 2 + CAST(SUBSTRING(@Valor, @Posicion, 1) AS BIGINT);
        SET @Posicion  = @Posicion + 1;
    END;

    RETURN CAST(@Resultado AS VARCHAR(64));
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_DecimalAOctal (@ValorDecimal VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Valor  VARCHAR(64) = LTRIM(RTRIM(@ValorDecimal));
    DECLARE @Numero BIGINT;
    DECLARE @Octal  VARCHAR(64) = '';

    IF @Valor IS NULL OR @Valor = '' OR @Valor LIKE '%[^0-9]%'
        RETURN NULL;

    SET @Numero = TRY_CAST(@Valor AS BIGINT);
    IF @Numero IS NULL
        RETURN NULL;

    IF @Numero = 0
        RETURN '0';

    WHILE @Numero > 0
    BEGIN
        SET @Octal  = CAST(@Numero % 8 AS VARCHAR(1)) + @Octal;
        SET @Numero = @Numero / 8;
    END;

    RETURN @Octal;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_OctalADecimal (@Octal VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Valor     VARCHAR(64) = LTRIM(RTRIM(@Octal));
    DECLARE @Resultado BIGINT = 0;
    DECLARE @Posicion  INT = 1;
    DECLARE @Longitud  INT;

    IF @Valor IS NULL OR @Valor = '' OR @Valor LIKE '%[^0-7]%' OR LEN(@Valor) > 21
        RETURN NULL;

    SET @Longitud = LEN(@Valor);

    WHILE @Posicion <= @Longitud
    BEGIN
        SET @Resultado = @Resultado * 8 + CAST(SUBSTRING(@Valor, @Posicion, 1) AS BIGINT);
        SET @Posicion  = @Posicion + 1;
    END;

    RETURN CAST(@Resultado AS VARCHAR(64));
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_DecimalAHexadecimal (@ValorDecimal VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Valor       VARCHAR(64) = LTRIM(RTRIM(@ValorDecimal));
    DECLARE @Numero      BIGINT;
    DECLARE @Hexadecimal VARCHAR(64) = '';
    DECLARE @Digitos     CHAR(16) = '0123456789ABCDEF';

    IF @Valor IS NULL OR @Valor = '' OR @Valor LIKE '%[^0-9]%'
        RETURN NULL;

    SET @Numero = TRY_CAST(@Valor AS BIGINT);
    IF @Numero IS NULL
        RETURN NULL;

    IF @Numero = 0
        RETURN '0';

    WHILE @Numero > 0
    BEGIN
        SET @Hexadecimal = SUBSTRING(@Digitos, CAST(@Numero % 16 AS INT) + 1, 1) + @Hexadecimal;
        SET @Numero      = @Numero / 16;
    END;

    RETURN @Hexadecimal;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_HexadecimalADecimal (@Hexadecimal VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Valor     VARCHAR(64) = UPPER(LTRIM(RTRIM(@Hexadecimal)));
    DECLARE @Digitos   CHAR(16) = '0123456789ABCDEF';
    DECLARE @Resultado BIGINT = 0;
    DECLARE @Posicion  INT = 1;
    DECLARE @Longitud  INT;

    IF LEFT(@Valor, 2) = '0X'
        SET @Valor = SUBSTRING(@Valor, 3, 64);

    IF @Valor IS NULL OR @Valor = '' OR @Valor LIKE '%[^0-9A-F]%' OR LEN(@Valor) > 15
        RETURN NULL;

    SET @Longitud = LEN(@Valor);

    WHILE @Posicion <= @Longitud
    BEGIN
        SET @Resultado = @Resultado * 16 + (CHARINDEX(SUBSTRING(@Valor, @Posicion, 1), @Digitos) - 1);
        SET @Posicion  = @Posicion + 1;
    END;

    RETURN CAST(@Resultado AS VARCHAR(64));
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_BinarioAHexadecimal (@Binario VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalAHexadecimal(dbo.fn_BinarioADecimal(@Binario));
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_HexadecimalABinario (@Hexadecimal VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalABinario(dbo.fn_HexadecimalADecimal(@Hexadecimal));
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_BinarioAOctal (@Binario VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalAOctal(dbo.fn_BinarioADecimal(@Binario));
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_OctalABinario (@Octal VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalABinario(dbo.fn_OctalADecimal(@Octal));
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RegistrarError
    @Origen          VARCHAR(150),
    @Mensaje         NVARCHAR(4000) = NULL,
    @UsuarioCreacion VARCHAR(50)    = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.BitacoraErrores (origen, numero_error, severidad, estado, linea, mensaje, fecha_creacion, usuario_creacion)
    VALUES
    (
        ISNULL(NULLIF(LTRIM(RTRIM(@Origen)), ''), 'Desconocido'),
        ERROR_NUMBER(),
        ERROR_SEVERITY(),
        ERROR_STATE(),
        ERROR_LINE(),
        COALESCE(@Mensaje, ERROR_MESSAGE(), N'Error no especificado.'),
        GETDATE(),
        ISNULL(NULLIF(LTRIM(RTRIM(@UsuarioCreacion)), ''), 'Sistema')
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LeerBitacoraErrores
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT id, origen, numero_error, severidad, estado, linea, mensaje,
               fecha_creacion, usuario_creacion, fecha_modificacion, usuario_modificacion
        FROM dbo.BitacoraErrores
        ORDER BY id DESC;
    END TRY
    BEGIN CATCH
        EXEC dbo.sp_RegistrarError @Origen = 'sp_LeerBitacoraErrores';
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CrearHistorialConversion
    @TipoOperacion   VARCHAR(100),
    @ValorEntrada    VARCHAR(64),
    @ValorSalida     VARCHAR(64),
    @FechaRegistro   DATETIME    = NULL,
    @UsuarioCreacion VARCHAR(50) = NULL,
    @Id              INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@TipoOperacion)), '') IS NULL
            THROW 50001, N'El tipo de operación es obligatorio.', 1;

        IF NULLIF(LTRIM(RTRIM(@ValorEntrada)), '') IS NULL
            THROW 50001, N'El valor de entrada es obligatorio.', 1;

        IF NULLIF(LTRIM(RTRIM(@ValorSalida)), '') IS NULL
            THROW 50001, N'El valor de salida es obligatorio.', 1;

        BEGIN TRANSACTION;

        INSERT INTO dbo.HistorialConversiones
            (tipo_operacion, valor_entrada, valor_salida, fecha_registro, fecha_creacion, usuario_creacion)
        VALUES
        (
            LTRIM(RTRIM(@TipoOperacion)),
            LTRIM(RTRIM(@ValorEntrada)),
            LTRIM(RTRIM(@ValorSalida)),
            ISNULL(@FechaRegistro, GETDATE()),
            GETDATE(),
            ISNULL(NULLIF(LTRIM(RTRIM(@UsuarioCreacion)), ''), 'Sistema')
        );

        SET @Id = CAST(SCOPE_IDENTITY() AS INT);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        EXEC dbo.sp_RegistrarError @Origen = 'sp_CrearHistorialConversion', @UsuarioCreacion = @UsuarioCreacion;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LeerHistorialConversiones
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT id, tipo_operacion, valor_entrada, valor_salida, fecha_registro,
               fecha_creacion, usuario_creacion, fecha_modificacion, usuario_modificacion
        FROM dbo.HistorialConversiones
        ORDER BY id DESC;
    END TRY
    BEGIN CATCH
        EXEC dbo.sp_RegistrarError @Origen = 'sp_LeerHistorialConversiones';
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BuscarHistorialConversionPorId
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT id, tipo_operacion, valor_entrada, valor_salida, fecha_registro,
               fecha_creacion, usuario_creacion, fecha_modificacion, usuario_modificacion
        FROM dbo.HistorialConversiones
        WHERE id = @Id;
    END TRY
    BEGIN CATCH
        EXEC dbo.sp_RegistrarError @Origen = 'sp_BuscarHistorialConversionPorId';
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BuscarHistorialConversionPorTipo
    @TipoOperacion VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT id, tipo_operacion, valor_entrada, valor_salida, fecha_registro,
               fecha_creacion, usuario_creacion, fecha_modificacion, usuario_modificacion
        FROM dbo.HistorialConversiones
        WHERE tipo_operacion LIKE '%' + LTRIM(RTRIM(@TipoOperacion)) + '%'
        ORDER BY id DESC;
    END TRY
    BEGIN CATCH
        EXEC dbo.sp_RegistrarError @Origen = 'sp_BuscarHistorialConversionPorTipo';
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ModificarHistorialConversion
    @Id                  INT,
    @TipoOperacion       VARCHAR(100),
    @ValorEntrada        VARCHAR(64),
    @ValorSalida         VARCHAR(64),
    @FechaRegistro       DATETIME    = NULL,
    @UsuarioModificacion VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@TipoOperacion)), '') IS NULL
            THROW 50001, N'El tipo de operación es obligatorio.', 1;

        IF NULLIF(LTRIM(RTRIM(@ValorEntrada)), '') IS NULL
            THROW 50001, N'El valor de entrada es obligatorio.', 1;

        IF NULLIF(LTRIM(RTRIM(@ValorSalida)), '') IS NULL
            THROW 50001, N'El valor de salida es obligatorio.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.HistorialConversiones WHERE id = @Id)
            THROW 50004, N'El registro del historial indicado no existe.', 1;

        BEGIN TRANSACTION;

        UPDATE dbo.HistorialConversiones
        SET tipo_operacion       = LTRIM(RTRIM(@TipoOperacion)),
            valor_entrada        = LTRIM(RTRIM(@ValorEntrada)),
            valor_salida         = LTRIM(RTRIM(@ValorSalida)),
            fecha_registro       = ISNULL(@FechaRegistro, fecha_registro),
            fecha_modificacion   = GETDATE(),
            usuario_modificacion = ISNULL(NULLIF(LTRIM(RTRIM(@UsuarioModificacion)), ''), 'Sistema')
        WHERE id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        EXEC dbo.sp_RegistrarError @Origen = 'sp_ModificarHistorialConversion', @UsuarioCreacion = @UsuarioModificacion;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_EliminarHistorialConversion
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.HistorialConversiones WHERE id = @Id)
            THROW 50004, N'El registro del historial indicado no existe.', 1;

        BEGIN TRANSACTION;

        DELETE FROM dbo.HistorialConversiones
        WHERE id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        EXEC dbo.sp_RegistrarError @Origen = 'sp_EliminarHistorialConversion';
        THROW;
    END CATCH;
END;
GO
