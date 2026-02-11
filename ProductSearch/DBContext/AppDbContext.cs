using Microsoft.EntityFrameworkCore;
using ProductSearchAPI.Models;

namespace ProductSearchAPI.DBContext 
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
    }
}

