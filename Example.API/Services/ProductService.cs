using Example.API.Data;
using Example.Shared.Models;
using Example.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace Example.API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        public ProductService(AppDbContext db) => _db = db;

        public Task<Product?> GetByNameAsync(string name, CancellationToken ct = default)
        {
            return _db.Set<Product>()
                      .AsNoTracking()
                      .FirstOrDefaultAsync(p => p.ProductName == name, ct); 
        }
    }
}
