using Dashboard.BLL;
using Dashboard.Common;
using Dashboard.DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductManager _productManager;

        public ProductController(IProductManager productManager) {
            _productManager = productManager;
        }
        [HttpGet]
        [Route("pagination")]
        public async Task<ActionResult<GeneralResult<IEnumerable<Product>>>> GetAllProducts(
            [FromQuery] PaginationParameters paginationParameters ,[FromQuery] ProductFiltersParameters filtersParameters)
        {
            var result = await _productManager.GetProductsWithPaginationAsync(paginationParameters, filtersParameters);
            return Ok(result);

        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> GetById([FromRoute] int id)
        {

            var result = await _productManager.GetProductByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> Create([FromBody] ProductCreateDto product)
        {

            var result = await _productManager.CreateProductAsync(product);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> Delete([FromRoute] int id)
        {

            var result = await _productManager.DeleteProductAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpPut]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> Edit( [FromBody] ProductEditDto product)
        {

            var result = await _productManager.EditProductAsync(product);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

    }
}
