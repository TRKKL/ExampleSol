
using Example.Shared.Models;

namespace Example.Shared.Services
{
    public interface IProductService
    {
        Task<Product?> GetByNameAsync(string name, CancellationToken ct = default);

    }
}
