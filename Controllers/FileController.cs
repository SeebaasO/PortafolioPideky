using Microsoft.AspNetCore.Mvc;
using PortafolioPideky.Model;
using PortafolioPideky.Services.IServices;

namespace PortafolioPideky.Controllers
{
    [Route("api/File")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IClientFile _clientFile;

        public FileController(IConfiguration configuration, IClientFile clientFile)
        {
            _configuration = configuration;
            _clientFile = clientFile;
        }

        [Route("ClientFile")]
        [HttpPost]
        [DisableRequestSizeLimit, RequestFormLimits(
            MultipartBodyLengthLimit = long.MaxValue,
            ValueLengthLimit = int.MaxValue)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> PostClientFile([FromForm] FileClient file)
        {
            if (!Request.Headers.ContainsKey("ApiKey"))
                return Unauthorized(new
                {
                    data = new
                    {
                        message = "No_Autorizado"
                    },
                    status = 401
                });

            if (Request.Headers["ApiKey"].ToString() != _configuration.GetValue<string>("Values:ApiKey"))
                return Unauthorized(new
                {
                    data = new
                    {
                        message = "No_Autorizado"
                    },
                    status = 401
                });

            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    data = new
                    {
                        message = "Error_estructura_no_valida"
                    },
                    status = 400
                });

            bool response = false;

            try
            {
                response = await _clientFile.SaveClientFile(file);

                if (!response)
                {
                    return BadRequest(new
                    {
                        data = new
                        {
                            message = "Error_estructura_no_valida"
                        },
                        status = 400
                    });
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            return Ok(new
            {
                data = new
                {
                    message = "Archivo_creado"
                },
                status = 200
            });
        }
    }
}
