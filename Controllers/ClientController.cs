using Microsoft.AspNetCore.Mvc;
using PortafolioPideky.Services.IServices;

namespace PortafolioPideky.Controllers
{
    [Route("api/Client")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientsPideky _client;

        public ClientController(IClientsPideky client)
        {
            _client = client;
        }

        [Route("GetClients")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetClientList()
        {
            bool result;

            try
            {
                result = await _client.GetClients();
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

        [Route("GetSalesAgent")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetSalesAgent()
        {
            bool result;

            try
            {
                result = await _client.GetSalesAgent();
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
