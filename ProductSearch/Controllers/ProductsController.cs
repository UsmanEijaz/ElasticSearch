using Microsoft.AspNetCore.Mvc;
using ProductSearchAPI.Models;
using ProductSearchAPI.Services;

namespace ProductSearchAPI.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductsController(ProductService service)
        {
            _service = service;
        }

        [HttpPost("sync")]
        public async Task<IActionResult> Sync()
        {
            await _service.SyncProductsAsync();
            return Ok("Indexed successfully");
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search(ProductSearchRequest req)
        {
            return Ok(await _service.SearchAsync(req));
        }

        [HttpGet("suggest")]
        public async Task<IActionResult> Suggest(string q)
        {
            return Ok(await _service.SuggestAsync(q));
        }
    }
}
