using Microsoft.EntityFrameworkCore;
using ProductSearchAPI.DBContext;
using ProductSearchAPI.Models;

namespace ProductSearchAPI.Repositories
{
    public class ProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }
    }

}
