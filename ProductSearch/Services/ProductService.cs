using ProductSearchAPI.Models;
using ProductSearchAPI.Repositories;

namespace ProductSearchAPI.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repo;
        private readonly ElasticService _elastic;

        public ProductService(ProductRepository repo,
                              ElasticService elastic)
        {
            _repo = repo;
            _elastic = elastic;
        }

        public async Task SyncProductsAsync()
        {
            var products = await _repo.GetAllAsync();
            await _elastic.IndexProductsAsync(products);
        }

        public async Task<object> SearchAsync(ProductSearchRequest req)
        {
            var result = await _elastic.SearchAsync(req);

            return new
            {
                Total = result.Total,
                Data = result.Documents
            };
        }

        public async Task<object> SuggestAsync(string text)
        {
            var result = await _elastic.SuggestAsync(text);

            return result.Documents.Select(d => d.Name);
        }
    }

}
