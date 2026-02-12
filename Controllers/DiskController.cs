using Microsoft.AspNetCore.Mvc;
using PortafolioPideky.Services.IServices;

namespace PortafolioPideky.Controllers
{
    [Route("api/Disk")]
    [ApiController]
    public class DiskController : ControllerBase
    {

        private readonly IDisk _disk;

        public DiskController(IDisk diskSpace)
        {
            _disk = diskSpace;
        }

        [Route("DiskSpaceAvailable")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> DiskSpaceAvailable()
        {
            bool result;

            try
            {
                result = await _disk.DiskSpaceAvailable();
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


