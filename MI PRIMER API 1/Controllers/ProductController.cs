using MI_PRIMER_API_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace MI_PRIMER_API_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;
        public ProductController(ProductService service) => _service =
        service;
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _service.GetAllProducts();
            return Ok(products);
        }
    }

}
