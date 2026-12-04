using APICalcu.Modelos;
using APICalcu.Repositorios;
using Microsoft.AspNetCore.Mvc;

namespace APICalcu.Controladores
{
        [Route("api/[controller]")]
        [ApiController]
        [Produces("application/json")]

        public class BitacoraErrorController : ControllerBase
        {
            private readonly BitacoraErrorRepository _repository;
            private readonly ILogger<BitacoraErrorController> _logger;

            public BitacoraErrorController(BitacoraErrorRepository repository, ILogger<BitacoraErrorController> logger)
            {
                _repository = repository;
                _logger = logger;
            }

            [HttpGet]
            [ProducesResponseType(typeof(List<BitacoraError>), StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<ActionResult<List<BitacoraError>>> LeerBitacoraErrores()
            {
                try
                {
                    return Ok(await _repository.LeerBitacoraErrores());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error no controlado al leer la bitácora de errores.");
                    return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                    {
                        Status = StatusCodes.Status500InternalServerError,
                        Title = "Error interno",
                        Detail = "No fue posible leer la bitácora de errores. Revise el log de la aplicación.",
                        Instance = HttpContext?.Request.Path.Value
                    });
                }
            }

            [HttpPost]
            [ProducesResponseType(StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<IActionResult> RegistrarError([FromBody] BitacoraError error)
            {
                var registrado = await _repository.RegistrarError(error.Origen, error.Mensaje, error.Usuario_Creacion);

                if (!registrado)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                    {
                        Status = StatusCodes.Status500InternalServerError,
                        Title = "Error interno",
                        Detail = "No fue posible registrar el error en la bitácora. Revise el log de la aplicación.",
                        Instance = HttpContext?.Request.Path.Value
                    });
                }

                return StatusCode(StatusCodes.Status201Created, new { mensaje = "Error registrado en la bitácora." });
            }
        }
}
