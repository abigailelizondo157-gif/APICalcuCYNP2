using APICalcu.Modelos;
using Microsoft.Data.SqlClient;
using System.Data;

namespace APICalcu.Repositorios
{
    public sealed class CalculadoraRepository
    {
        private readonly string cadenaConexion;

        public CalculadoraRepository(IConfiguration configuracion)
        {
            cadenaConexion = configuracion.GetConnectionString("Calculadora")
                ?? throw new InvalidOperationException(
                    "Falta la cadena de conexión Calculadora.");
        }

        // Cada acción del controlador proporciona un nombre fijo de función.
        public async Task<string?> ConvertirAsync(
            string funcion, string valorEntrada, CancellationToken cancelacion)
        {
            await using var conexion = new SqlConnection(cadenaConexion);
            await using var comando = new SqlCommand(
                $"SELECT dbo.{funcion}(@ValorEntrada);", conexion);

            comando.Parameters.Add("@ValorEntrada", SqlDbType.VarChar, 64)
                .Value = valorEntrada;

            await conexion.OpenAsync(cancelacion);
            return await comando.ExecuteScalarAsync(cancelacion) as string;
        }

        public Task<List<HistorialConversiones>> ListarAsync(
            CancellationToken cancelacion) =>
            ConsultarAsync("dbo.sp_ObtenerHistorialConversiones", null, cancelacion);

        public async Task<HistorialConversiones?> ObtenerAsync(
            int identificador, CancellationToken cancelacion)
        {
            var registros = await ConsultarAsync(
                "dbo.sp_ObtenerHistorialConversionPorIdentificador",
                identificador, cancelacion);

            return registros.SingleOrDefault();
        }

        public Task<int> InsertarAsync(
            Historial historial, CancellationToken cancelacion) =>
            EjecutarEscalarAsync(
                "dbo.sp_InsertarHistorialConversion", null, historial, cancelacion);

        public Task<int> ActualizarAsync(
            int identificador, Historial historial, CancellationToken cancelacion) =>
            EjecutarEscalarAsync(
                "dbo.sp_ActualizarHistorialConversion", identificador, historial, cancelacion);

        public Task<int> EliminarAsync(
            int identificador, CancellationToken cancelacion) =>
            EjecutarEscalarAsync(
                "dbo.sp_EliminarHistorialConversion", identificador, null, cancelacion);

        private async Task<List<HistorialConversiones>> ConsultarAsync(
            string procedimiento, int? identificador, CancellationToken cancelacion)
        {
            await using var conexion = new SqlConnection(cadenaConexion);
            await using var comando = CrearComando(conexion, procedimiento, identificador);
            await conexion.OpenAsync(cancelacion);
            await using var lector = await comando.ExecuteReaderAsync(cancelacion);

            var registros = new List<HistorialConversiones>();

            while (await lector.ReadAsync(cancelacion))
            {
                registros.Add(new HistorialConversiones
                {
                    Identificador = lector.GetInt32(0),
                    TipoOperacion = lector.GetString(1),
                    ValorEntrada = lector.GetString(2),
                    ValorSalida = lector.GetString(3),
                    FechaCreacion = lector.GetDateTime(4),
                    UsuarioCreacion = lector.GetString(5),
                    FechaModificacion = lector.IsDBNull(6) ? null : lector.GetDateTime(6),
                    UsuarioModificacion = lector.IsDBNull(7) ? null : lector.GetString(7)
                });
            }

            return registros;
        }

        private async Task<int> EjecutarEscalarAsync(
            string procedimiento, int? identificador,
            Historial? historial, CancellationToken cancelacion)
        {
            await using var conexion = new SqlConnection(cadenaConexion);
            await using var comando = CrearComando(conexion, procedimiento, identificador);

            if (historial is not null)
            {
                comando.Parameters.Add("@TipoOperacion", SqlDbType.VarChar, 100)
                    .Value = historial.TipoOperacion;
                comando.Parameters.Add("@ValorEntrada", SqlDbType.VarChar, 64)
                    .Value = historial.ValorEntrada;
                comando.Parameters.Add("@ValorSalida", SqlDbType.VarChar, 64)
                    .Value = historial.ValorSalida;
            }

            await conexion.OpenAsync(cancelacion);

            return await comando.ExecuteScalarAsync(cancelacion) is int resultado
                ? resultado
                : throw new InvalidOperationException(
                    $"El procedimiento {procedimiento} no devolvió el entero esperado.");
        }

        private static SqlCommand CrearComando(
            SqlConnection conexion, string procedimiento, int? identificador)
        {
            var comando = new SqlCommand(procedimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (identificador.HasValue)
                comando.Parameters.Add("@Identificador", SqlDbType.Int)
                    .Value = identificador.Value;

            return comando;
        }
    }
}
