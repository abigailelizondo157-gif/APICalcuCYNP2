using APICalcu.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace APICalcu.Repositorios
{
    public class HistorialConversionRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HistorialConversionRepository> _logger;

        public HistorialConversionRepository(AppDbContext context, ILogger<HistorialConversionRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> CrearHistorialConversion(HistorialConversiones historial)
        {
            try
            {
                var parametroId = new SqlParameter("@Id", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };

                var parametros = new[]
                {
                    new SqlParameter("@TipoOperacion", SqlDbType.VarChar, 100) { Value = historial.Tipo_Operacion },
                    new SqlParameter("@ValorEntrada", SqlDbType.VarChar, 64) { Value = historial.Valor_Entrada },
                    new SqlParameter("@ValorSalida", SqlDbType.VarChar, 64) { Value = historial.Valor_Salida },
                    new SqlParameter("@FechaRegistro", SqlDbType.DateTime) { Value = FechaONulo(historial.Fecha_Registro) },
                    new SqlParameter("@UsuarioCreacion", SqlDbType.VarChar, 50) { Value = ValorONulo(historial.Usuario_Creacion) },
                    parametroId
                };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC dbo.sp_CrearHistorialConversion @TipoOperacion, @ValorEntrada, @ValorSalida, @FechaRegistro, @UsuarioCreacion, @Id OUTPUT",
                    parametros);

                var nuevoId = Convert.ToInt32(parametroId.Value);
                _logger.LogInformation("Historial de conversión {Id} creado ({TipoOperacion}).", nuevoId, historial.Tipo_Operacion);
                return nuevoId;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error de SQL Server al crear el historial de conversión.");
                if (ManejoErroresSql.EsErrorDeNegocio(ex, out var excepcionTraducida))
                {
                    throw excepcionTraducida;
                }
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al crear el historial de conversión.");
                throw;
            }
        }

        public async Task<List<HistorialConversiones>> LeerHistorialConversiones()
        {
            try
            {
                return await _context.HistorialConversiones
                    .FromSqlRaw("EXEC dbo.sp_LeerHistorialConversiones")
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al leer el historial de conversiones.");
                throw;
            }
        }

        public async Task<HistorialConversiones?> BuscarHistorialConversionPorId(int id)
        {
            try
            {
                var parametro = new SqlParameter("@Id", SqlDbType.Int) { Value = id };

                var resultado = await _context.HistorialConversiones
                    .FromSqlRaw("EXEC dbo.sp_BuscarHistorialConversionPorId @Id", parametro)
                    .AsNoTracking()
                    .ToListAsync();

                return resultado.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar el historial de conversión {Id}.", id);
                throw;
            }
        }

        public async Task<List<HistorialConversiones>> BuscarHistorialConversionPorTipo(string tipoOperacion)
        {
            try
            {
                var parametro = new SqlParameter("@TipoOperacion", SqlDbType.VarChar, 100) { Value = tipoOperacion };

                return await _context.HistorialConversiones
                    .FromSqlRaw("EXEC dbo.sp_BuscarHistorialConversionPorTipo @TipoOperacion", parametro)
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar el historial por tipo de operación '{TipoOperacion}'.", tipoOperacion);
                throw;
            }
        }

        public async Task ModificarHistorialConversion(HistorialConversiones historial)
        {
            try
            {
                var parametros = new[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = historial.Id },
                    new SqlParameter("@TipoOperacion", SqlDbType.VarChar, 100) { Value = historial.Tipo_Operacion },
                    new SqlParameter("@ValorEntrada", SqlDbType.VarChar, 64) { Value = historial.Valor_Entrada },
                    new SqlParameter("@ValorSalida", SqlDbType.VarChar, 64) { Value = historial.Valor_Salida },
                    new SqlParameter("@FechaRegistro", SqlDbType.DateTime) { Value = FechaONulo(historial.Fecha_Registro) },
                    new SqlParameter("@UsuarioModificacion", SqlDbType.VarChar, 50) { Value = ValorONulo(historial.Usuario_Modificacion) }
                };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC dbo.sp_ModificarHistorialConversion @Id, @TipoOperacion, @ValorEntrada, @ValorSalida, @FechaRegistro, @UsuarioModificacion",
                    parametros);

                _logger.LogInformation("Historial de conversión {Id} modificado.", historial.Id);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error de SQL Server al modificar el historial de conversión {Id}.", historial.Id);
                if (ManejoErroresSql.EsErrorDeNegocio(ex, out var excepcionTraducida))
                {
                    throw excepcionTraducida;
                }
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al modificar el historial de conversión {Id}.", historial.Id);
                throw;
            }
        }

        public async Task EliminarHistorialConversion(int id)
        {
            try
            {
                var parametro = new SqlParameter("@Id", SqlDbType.Int) { Value = id };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC dbo.sp_EliminarHistorialConversion @Id", parametro);

                _logger.LogInformation("Historial de conversión {Id} eliminado.", id);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error de SQL Server al eliminar el historial de conversión {Id}.", id);
                if (ManejoErroresSql.EsErrorDeNegocio(ex, out var excepcionTraducida))
                {
                    throw excepcionTraducida;
                }
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al eliminar el historial de conversión {Id}.", id);
                throw;
            }
        }

        private static object FechaONulo(DateTime? fecha)
        {
            return fecha.HasValue ? (object)fecha.Value : DBNull.Value;
        }

        private static object ValorONulo(string? valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? (object)DBNull.Value : valor.Trim();
        }
    }
}
