create database Calculadora; 
go

use Calculadora;
go 
-- =============================================
-- CREACIÓN DE LA TABLA DE HISTORIAL
-- =============================================
CREATE TABLE dbo.HistorialConversiones (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TipoOperacion VARCHAR(100) NOT NULL,  
    ValorEntrada VARCHAR(64) NOT NULL,
    ValorSalida VARCHAR(64) NOT NULL,
    FechaRegistro DATETIME DEFAULT GETDATE(),
    fecha_creacion DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    usuario_creacion NVARCHAR(128) NOT NULL DEFAULT ORIGINAL_LOGIN(),
    fecha_modificacion DATETIME2(0) NULL,
    usuario_modificacion NVARCHAR(128) NULL
);
GO

-- =============================================
-- 1. DECIMAL A BINARIO
-- =============================================
CREATE FUNCTION dbo.fn_DecimalABinario (@DecimalStr VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Decimal INT = CAST(@DecimalStr AS INT);
    DECLARE @Bin VARCHAR(64) = '';
    IF @Decimal = 0 SET @Bin = '0';
    WHILE @Decimal > 0
    BEGIN
        SET @Bin = CAST((@Decimal % 2) AS VARCHAR) + @Bin;
        SET @Decimal = @Decimal / 2;
    END
    RETURN @Bin;
END;
GO

-- =============================================
-- 2. BINARIO A DECIMAL
-- =============================================
CREATE FUNCTION dbo.fn_BinarioADecimal (@Bin VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Decimal INT = 0, @i INT = 1, @Len INT = LEN(@Bin);
    WHILE @i <= @Len
    BEGIN
        SET @Decimal = @Decimal + CAST(SUBSTRING(@Bin, @Len - @i + 1, 1) AS INT) * POWER(2, @i - 1);
        SET @i = @i + 1;
    END
    RETURN CAST(@Decimal AS VARCHAR(64));
END;
GO

-- =============================================
-- 3. DECIMAL A OCTAL
-- =============================================
CREATE FUNCTION dbo.fn_DecimalAOctal (@DecimalStr VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Decimal INT = CAST(@DecimalStr AS INT);
    DECLARE @Octal VARCHAR(64) = '';
    IF @Decimal = 0 SET @Octal = '0';
    WHILE @Decimal > 0
    BEGIN
        SET @Octal = CAST((@Decimal % 8) AS VARCHAR) + @Octal;
        SET @Decimal = @Decimal / 8;
    END
    RETURN @Octal;
END;
GO

-- =============================================
-- 4. OCTAL A DECIMAL
-- =============================================
CREATE FUNCTION dbo.fn_OctalADecimal (@Octal VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Decimal INT = 0, @i INT = 1, @Len INT = LEN(@Octal);
    WHILE @i <= @Len
    BEGIN
        SET @Decimal = @Decimal + CAST(SUBSTRING(@Octal, @Len - @i + 1, 1) AS INT) * POWER(8, @i - 1);
        SET @i = @i + 1;
    END
    RETURN CAST(@Decimal AS VARCHAR(64));
END;
GO

-- =============================================
-- 5. DECIMAL A HEXADECIMAL
-- =============================================
CREATE FUNCTION dbo.fn_DecimalAHexadecimal (@DecimalStr VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Decimal INT = CAST(@DecimalStr AS INT);
    RETURN FORMAT(@Decimal, 'X');
END;
GO

-- =============================================
-- 6. HEXADECIMAL A DECIMAL
-- =============================================
CREATE FUNCTION dbo.fn_HexadecimalADecimal (@Hex VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Decimal INT;
    -- Convertimos de Hexadecimal a INT
    SET @Decimal = CONVERT(INT, CONVERT(VARBINARY, '0x' + @Hex, 1));
    RETURN CAST(@Decimal AS VARCHAR(64));
END;
GO

-- =============================================
-- 7. BINARIO A HEXADECIMAL
-- =============================================
CREATE FUNCTION dbo.fn_BinarioAHexadecimal (@Bin VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalAHexadecimal(dbo.fn_BinarioADecimal(@Bin));
END;
GO

-- =============================================
-- 8. HEXADECIMAL A BINARIO
-- =============================================
CREATE FUNCTION dbo.fn_HexadecimalABinario (@Hex VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalABinario(dbo.fn_HexadecimalADecimal(@Hex));
END;
GO

-- =============================================
-- 9. BINARIO A OCTAL
-- =============================================
CREATE FUNCTION dbo.fn_BinarioAOctal (@Bin VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalAOctal(dbo.fn_BinarioADecimal(@Bin));
END;
GO

-- =============================================
-- 10. OCTAL A BINARIO
-- =============================================
CREATE FUNCTION dbo.fn_OctalABinario (@Octal VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalABinario(dbo.fn_OctalADecimal(@Octal));
END;
GO
 