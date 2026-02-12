using Microsoft.AspNetCore.Mvc;
using PortafolioPideky.Services.IServices;

namespace PortafolioPideky.Controllers
{
    [Route("api/Server")]
    [ApiController]
    public class ServerController : ControllerBase
    {
        private readonly IServer _server;

        public ServerController(IServer server)
        {
            _server = server;
        }

        [Route("Start")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> StartServer()
        {
            bool result;

            try
            {
                result = await _server.StartServer();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            return Ok(new
            {
                data = new
                {
                    message = result
                },
                status = 200
            });
        }

        [Route("Stop")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> StopServer()
        {
            bool result;

            try
            {
                result = await _server.StopServer();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            return Ok(new
            {
                data = new
                {
                    message = result
                },
                status = 200
            });
        }
    }
}
