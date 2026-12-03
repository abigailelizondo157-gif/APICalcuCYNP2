using APICalcu.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace APICalcu.Repositorios
{
    public class BitacoraErrorRepository
    {
        private const int LongitudMaximaOrigen = 150;
        private const int LongitudMaximaMensaje = 4000;
        private const int LongitudMaximaUsuario = 50;

        private readonly AppDbContext _context;
        private readonly ILogger<BitacoraErrorRepository> _logger;

        public BitacoraErrorRepository(AppDbContext context, ILogger<BitacoraErrorRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> RegistrarError(string origen, string mensaje, string? usuario = null)
        {
            try
            {
                var parametros = new[]
                {
                    new SqlParameter("@Origen", SqlDbType.VarChar, LongitudMaximaOrigen)
                    {
                        Value = Recortar(origen, LongitudMaximaOrigen)
                    },
                    new SqlParameter("@Mensaje", SqlDbType.NVarChar, LongitudMaximaMensaje)
                    {
                        Value = Recortar(mensaje, LongitudMaximaMensaje)
                    },
                    new SqlParameter("@UsuarioCreacion", SqlDbType.VarChar, LongitudMaximaUsuario)
                    {
                        Value = string.IsNullOrWhiteSpace(usuario)
                            ? (object)DBNull.Value
                            : Recortar(usuario, LongitudMaximaUsuario)
                    }
                };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC dbo.sp_RegistrarError @Origen, @Mensaje, @UsuarioCreacion", parametros);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex,
                    "No se pudo registrar en la bitácora el error de {Origen}: {Mensaje}", origen, mensaje);
                return false;
            }
        }

        public async Task<List<BitacoraError>> LeerBitacoraErrores()
        {
            try
            {
                return await _context.BitacoraErrores 
                    .FromSqlRaw("EXEC dbo.sp_LeerBitacoraErrores")
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al leer la bitácora de errores.");
                throw;
            }
        }

        private static string Recortar(string? texto, int longitudMaxima)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return "Sin detalle";
            }

            texto = texto.Trim();
            return texto.Length <= longitudMaxima ? texto : texto[..longitudMaxima];
        }
    }
}

