using APICalcu.Modelos;
using APICalcu.Repositorios;
using Microsoft.AspNetCore.Mvc;

namespace APICalcu.Controladores
{
  
        [Route("api/[controller]")]
        [ApiController]
        [Produces("application/json")]
        public class HistorialConversionController : ControllerBase
        {
            private readonly HistorialConversionRepository _repository;
            private readonly BitacoraErrorRepository _bitacoraRepository;
            private readonly ILogger<HistorialConversionController> _logger;

            public HistorialConversionController(
                HistorialConversionRepository repository,
                BitacoraErrorRepository bitacoraRepository,
                ILogger<HistorialConversionController> logger)
            {
                _repository = repository;
                _bitacoraRepository = bitacoraRepository;
                _logger = logger;
            }

            [HttpPost]
            [ProducesResponseType(typeof(HistorialConversiones), StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<ActionResult<HistorialConversiones>> CrearHistorialConversion([FromBody] HistorialConversiones historial)
            {
                var errorValidacion = ValidarHistorial(historial);
                if (errorValidacion != null)
                {
                    return BadRequest(CrearProblema(StatusCodes.Status400BadRequest, "Datos inválidos", errorValidacion));
                }

                try
                {
                    var nuevoId = await _repository.CrearHistorialConversion(historial);
                    var creado = await _repository.BuscarHistorialConversionPorId(nuevoId);

                    return CreatedAtAction(nameof(BuscarHistorialConversionPorId), new { id = nuevoId }, creado);
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(CrearProblema(StatusCodes.Status400BadRequest, "Datos inválidos", ex.Message));
                }
                catch (Exception ex)
                {
                    return await ErrorInterno(ex, nameof(CrearHistorialConversion), historial.Usuario_Creacion);
                }
            }

            [HttpGet]
            [ProducesResponseType(typeof(List<HistorialConversiones>), StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<ActionResult<List<HistorialConversiones>>> LeerHistorialConversiones()
            {
                try
                {
                    return Ok(await _repository.LeerHistorialConversiones());
                }
                catch (Exception ex)
                {
                    return await ErrorInterno(ex, nameof(LeerHistorialConversiones));
                }
            }

            [HttpPut("{id:int}")]
            [ProducesResponseType(StatusCodes.Status204NoContent)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<IActionResult> ModificarHistorialConversion(int id, [FromBody] HistorialConversiones historial)
            {
                if (id != historial.Id)
                {
                    return BadRequest(CrearProblema(StatusCodes.Status400BadRequest, "Datos inválidos",
                        "El Id de la URL no coincide con el Id del cuerpo de la solicitud."));
                }

                var errorValidacion = ValidarHistorial(historial);
                if (errorValidacion != null)
                {
                    return BadRequest(CrearProblema(StatusCodes.Status400BadRequest, "Datos inválidos", errorValidacion));
                }

                try
                {
                    await _repository.ModificarHistorialConversion(historial);
                    return NoContent();
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(CrearProblema(StatusCodes.Status400BadRequest, "Datos inválidos", ex.Message));
                }
                catch (KeyNotFoundException ex)
                {
                    return NotFound(CrearProblema(StatusCodes.Status404NotFound, "Registro no encontrado", ex.Message));
                }
                catch (Exception ex)
                {
                    return await ErrorInterno(ex, nameof(ModificarHistorialConversion), historial.Usuario_Modificacion);
                }
            }

            [HttpDelete("{id:int}")]
            [ProducesResponseType(StatusCodes.Status204NoContent)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<IActionResult> EliminarHistorialConversion(int id)
            {
                try
                {
                    await _repository.EliminarHistorialConversion(id);
                    return NoContent();
                }
                catch (KeyNotFoundException ex)
                {
                    return NotFound(CrearProblema(StatusCodes.Status404NotFound, "Registro no encontrado", ex.Message));
                }
                catch (Exception ex)
                {
                    return await ErrorInterno(ex, nameof(EliminarHistorialConversion));
                }
            }

            [HttpGet("id/{id:int}")]
            [ProducesResponseType(typeof(HistorialConversiones), StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<ActionResult<HistorialConversiones>> BuscarHistorialConversionPorId(int id)
            {
                try
                {
                    var historial = await _repository.BuscarHistorialConversionPorId(id);
                    if (historial == null)
                    {
                        return NotFound(CrearProblema(StatusCodes.Status404NotFound, "Registro no encontrado",
                            $"No existe un registro del historial con Id {id}."));
                    }

                    return Ok(historial);
                }
                catch (Exception ex)
                {
                    return await ErrorInterno(ex, nameof(BuscarHistorialConversionPorId));
                }
            }

            [HttpGet("tipo/{tipoOperacion}")]
            [ProducesResponseType(typeof(List<HistorialConversiones>), StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<ActionResult<List<HistorialConversiones>>> BuscarHistorialConversionPorTipo(string tipoOperacion)
            {
                if (string.IsNullOrWhiteSpace(tipoOperacion) || tipoOperacion.Length > 100)
                {
                    return BadRequest(CrearProblema(StatusCodes.Status400BadRequest, "Datos inválidos",
                        "El tipo de operación es obligatorio y no puede superar los 100 caracteres."));
                }

                try
                {
                    return Ok(await _repository.BuscarHistorialConversionPorTipo(tipoOperacion));
                }
                catch (Exception ex)
                {
                    return await ErrorInterno(ex, nameof(BuscarHistorialConversionPorTipo));
                }
            }

            private static string? ValidarHistorial(HistorialConversiones historial)
            {
                if (string.IsNullOrWhiteSpace(historial.Tipo_Operacion) || historial.Tipo_Operacion.Length > 100)
                {
                    return "El tipo de operación es obligatorio y no puede superar los 100 caracteres.";
                }

                if (string.IsNullOrWhiteSpace(historial.Valor_Entrada) || historial.Valor_Entrada.Length > 64)
                {
                    return "El valor de entrada es obligatorio y no puede superar los 64 caracteres.";
                }

                if (string.IsNullOrWhiteSpace(historial.Valor_Salida) || historial.Valor_Salida.Length > 64)
                {
                    return "El valor de salida es obligatorio y no puede superar los 64 caracteres.";
                }

                if ((historial.Usuario_Creacion?.Length ?? 0) > 50 || (historial.Usuario_Modificacion?.Length ?? 0) > 50)
                {
                    return "El usuario no puede superar los 50 caracteres.";
                }

                return null;
            }

            private async Task<ObjectResult> ErrorInterno(Exception ex, string metodo, string? usuario = null)
            {
                var origen = $"{nameof(HistorialConversionController)}.{metodo}";
                _logger.LogError(ex, "Error no controlado en {Origen}.", origen);
                await _bitacoraRepository.RegistrarError(origen, ex.GetBaseException().Message, usuario);

                return StatusCode(StatusCodes.Status500InternalServerError,
                    CrearProblema(StatusCodes.Status500InternalServerError, "Error interno",
                        "Ocurrió un error al procesar la solicitud. El detalle quedó registrado en la bitácora."));
            }

            private ProblemDetails CrearProblema(int estado, string titulo, string detalle)
            {
                return new ProblemDetails
                {
                    Status = estado,
                    Title = titulo,
                    Detail = detalle,
                    Instance = HttpContext?.Request.Path.Value
                };
            }
        }
    }
