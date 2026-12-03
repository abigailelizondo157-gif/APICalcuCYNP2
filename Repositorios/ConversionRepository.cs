using APICalcu.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace APICalcu.Repositorios
{
    public class ConversionRepository
    {
        public const string FuncionDecimalABinario = "fn_DecimalABinario";
        public const string FuncionBinarioADecimal = "fn_BinarioADecimal";
        public const string FuncionDecimalAOctal = "fn_DecimalAOctal";
        public const string FuncionOctalADecimal = "fn_OctalADecimal";
        public const string FuncionDecimalAHexadecimal = "fn_DecimalAHexadecimal";
        public const string FuncionHexadecimalADecimal = "fn_HexadecimalADecimal";
        public const string FuncionBinarioAHexadecimal = "fn_BinarioAHexadecimal";
        public const string FuncionHexadecimalABinario = "fn_HexadecimalABinario";
        public const string FuncionBinarioAOctal = "fn_BinarioAOctal";
        public const string FuncionOctalABinario = "fn_OctalABinario";

        private static readonly HashSet<string> FuncionesPermitidas = new(StringComparer.Ordinal)
        {
            FuncionDecimalABinario, FuncionBinarioADecimal,
            FuncionDecimalAOctal, FuncionOctalADecimal,
            FuncionDecimalAHexadecimal, FuncionHexadecimalADecimal,
            FuncionBinarioAHexadecimal, FuncionHexadecimalABinario,
            FuncionBinarioAOctal, FuncionOctalABinario
        };

        private readonly AppDbContext _context;
        private readonly ILogger<ConversionRepository> _logger;

        public ConversionRepository(AppDbContext context, ILogger<ConversionRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Task<string?> DecimalABinario(string valorDecimal) =>
            EjecutarFuncion(FuncionDecimalABinario, valorDecimal);

        public Task<string?> BinarioADecimal(string binario) =>
            EjecutarFuncion(FuncionBinarioADecimal, binario);

        public Task<string?> DecimalAOctal(string valorDecimal) =>
            EjecutarFuncion(FuncionDecimalAOctal, valorDecimal);

        public Task<string?> OctalADecimal(string octal) =>
            EjecutarFuncion(FuncionOctalADecimal, octal);

        public Task<string?> DecimalAHexadecimal(string valorDecimal) =>
            EjecutarFuncion(FuncionDecimalAHexadecimal, valorDecimal);

        public Task<string?> HexadecimalADecimal(string hexadecimal) =>
            EjecutarFuncion(FuncionHexadecimalADecimal, hexadecimal);

        public Task<string?> BinarioAHexadecimal(string binario) =>
            EjecutarFuncion(FuncionBinarioAHexadecimal, binario);

        public Task<string?> HexadecimalABinario(string hexadecimal) =>
            EjecutarFuncion(FuncionHexadecimalABinario, hexadecimal);

        public Task<string?> BinarioAOctal(string binario) =>
            EjecutarFuncion(FuncionBinarioAOctal, binario);

        public Task<string?> OctalABinario(string octal) =>
            EjecutarFuncion(FuncionOctalABinario, octal);

        private async Task<string?> EjecutarFuncion(string nombreFuncion, string valor)
        {
            if (!FuncionesPermitidas.Contains(nombreFuncion))
            {
                throw new InvalidOperationException($"La función '{nombreFuncion}' no está permitida.");
            }

            try
            {
                var parametro = new SqlParameter("@Valor", SqlDbType.VarChar, 64) { Value = valor };
                var consulta = "SELECT dbo." + nombreFuncion + "(@Valor) AS Value";

                var resultado = await _context.Database
                    .SqlQueryRaw<string?>(consulta, parametro)
                    .ToListAsync();

                var valorSalida = resultado.FirstOrDefault();
                _logger.LogInformation("{Funcion}('{Entrada}') = '{Salida}'", nombreFuncion, valor, valorSalida ?? "NULL");
                return valorSalida;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al ejecutar la función {Funcion} con el valor '{Valor}'.", nombreFuncion, valor);
                throw;
            }
        }
    }
}
