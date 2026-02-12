using Microsoft.AspNetCore.Mvc;
using PortafolioPideky.Services.IServices;

namespace PortafolioPideky.Controllers
{
    [Route("api/PIM")]
    [ApiController]
    public class PIMController : ControllerBase
    {
        private readonly IPIMProduct _pimProduct;

        public PIMController(IPIMProduct pimProduct)
        {
            _pimProduct = pimProduct;
        }

        [Route("ProductList")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetProductList()
        {
            bool result;

            try
            {
                result = await _pimProduct.GetProductList();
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


        [Route("ProductGET")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> ConsultarProductoGET()
        {

            bool result;

            try
            {
                result = await _pimProduct.GetProduct();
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
