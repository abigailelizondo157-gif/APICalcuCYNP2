using APICalcu.Modelos;
using APICalcu.Repositorios;
using Microsoft.AspNetCore.Mvc;

namespace APICalcu.Controladores
{

    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ConversionController : ControllerBase
    {
        private readonly ConversionRepository _conversionRepository;
        private readonly HistorialConversionRepository _historialRepository;
        private readonly BitacoraErrorRepository _bitacoraRepository;
        private readonly ILogger<ConversionController> _logger;

        public ConversionController(
            ConversionRepository conversionRepository,
            HistorialConversionRepository historialRepository,
            BitacoraErrorRepository bitacoraRepository,
            ILogger<ConversionController> logger)
        {
            _conversionRepository = conversionRepository;
            _historialRepository = historialRepository;
            _bitacoraRepository = bitacoraRepository;
            _logger = logger;
        }

        [HttpPost("decimal-a-binario")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> DecimalABinario([FromBody] SolicitudConversion solicitud) =>
            Convertir("DecimalABinario", "decimal", solicitud, _conversionRepository.DecimalABinario);

        [HttpPost("binario-a-decimal")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> BinarioADecimal([FromBody] SolicitudConversion solicitud) =>
            Convertir("BinarioADecimal", "binario", solicitud, _conversionRepository.BinarioADecimal);

        [HttpPost("decimal-a-octal")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> DecimalAOctal([FromBody] SolicitudConversion solicitud) =>
            Convertir("DecimalAOctal", "decimal", solicitud, _conversionRepository.DecimalAOctal);

        [HttpPost("octal-a-decimal")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> OctalADecimal([FromBody] SolicitudConversion solicitud) =>
            Convertir("OctalADecimal", "octal", solicitud, _conversionRepository.OctalADecimal);

        [HttpPost("decimal-a-hexadecimal")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> DecimalAHexadecimal([FromBody] SolicitudConversion solicitud) =>
            Convertir("DecimalAHexadecimal", "decimal", solicitud, _conversionRepository.DecimalAHexadecimal);

        [HttpPost("hexadecimal-a-decimal")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> HexadecimalADecimal([FromBody] SolicitudConversion solicitud) =>
            Convertir("HexadecimalADecimal", "hexadecimal", solicitud, _conversionRepository.HexadecimalADecimal);

        [HttpPost("binario-a-hexadecimal")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> BinarioAHexadecimal([FromBody] SolicitudConversion solicitud) =>
            Convertir("BinarioAHexadecimal", "binario", solicitud, _conversionRepository.BinarioAHexadecimal);

        [HttpPost("hexadecimal-a-binario")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> HexadecimalABinario([FromBody] SolicitudConversion solicitud) =>
            Convertir("HexadecimalABinario", "hexadecimal", solicitud, _conversionRepository.HexadecimalABinario);

        [HttpPost("binario-a-octal")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> BinarioAOctal([FromBody] SolicitudConversion solicitud) =>
            Convertir("BinarioAOctal", "binario", solicitud, _conversionRepository.BinarioAOctal);

        [HttpPost("octal-a-binario")]
        [ProducesResponseType(typeof(ResultadoConversion), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<ResultadoConversion>> OctalABinario([FromBody] SolicitudConversion solicitud) =>
            Convertir("OctalABinario", "octal", solicitud, _conversionRepository.OctalABinario);

        private async Task<ActionResult<ResultadoConversion>> Convertir(
            string tipoOperacion,
            string baseOrigen,
            SolicitudConversion solicitud,
            Func<string, Task<string?>> funcionConversion)
        {
            var valorEntrada = solicitud.Valor.Trim();

            if (valorEntrada.Length == 0 || valorEntrada.Length > 64 || (solicitud.Usuario?.Length ?? 0) > 50)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Datos inválidos",
                    Detail = "El valor es obligatorio (máximo 64 caracteres) y el usuario no puede superar los 50 caracteres.",
                    Instance = HttpContext?.Request.Path.Value
                });
            }

            try
            {
                var valorSalida = await funcionConversion(valorEntrada);

                if (valorSalida == null)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Valor inválido",
                        Detail = $"'{valorEntrada}' no es un número {baseOrigen} válido o excede el rango permitido.",
                        Instance = HttpContext?.Request.Path.Value
                    });
                }

                int? idHistorial = null;
                if (solicitud.Registar_Historial)
                {
                    idHistorial = await _historialRepository.CrearHistorialConversion(new HistorialConversiones
                    {
                        Tipo_Operacion = tipoOperacion,
                        Valor_Entrada = valorEntrada,
                        Valor_Salida = valorSalida,
                        Fecha_Registro = DateTime.Now,
                        Usuario_Creacion = solicitud.Usuario
                    });
                }

                return Ok(new ResultadoConversion
                {
                    Tipo_Operacion = tipoOperacion,
                    Valor_Entrada = valorEntrada,
                    Valor_Salida = valorSalida,
                    Id_Historial = idHistorial
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Datos inválidos",
                    Detail = ex.Message,
                    Instance = HttpContext?.Request.Path.Value
                });
            }
            catch (Exception ex)
            {
                var origen = $"{nameof(ConversionController)}.{tipoOperacion}";
                _logger.LogError(ex, "Error no controlado en {Origen} con el valor '{Valor}'.", origen, valorEntrada);
                await _bitacoraRepository.RegistrarError(origen, ex.GetBaseException().Message, solicitud.Usuario);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Error interno",
                    Detail = "Ocurrió un error al realizar la conversión. El detalle quedó registrado en la bitácora.",
                    Instance = HttpContext?.Request.Path.Value
                });
            }
        }
    }
}
