using Microsoft.AspNetCore.Mvc;
using PortafolioPideky.Services.IServices;

namespace PortafolioPideky.Controllers
{
    [Route("api/SendFile")]
    [ApiController]
    public class SendFileController : ControllerBase
    {
        private readonly ISendFile _sendFile;

        public SendFileController(ISendFile sendFile)
        {
            _sendFile = sendFile;
        }

        [Route("SendPortafolio")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> SendPortafolio()
        {
            bool result;

            try
            {
                result = await _sendFile.SendPortafolio();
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
