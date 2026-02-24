using System.Net.Http.Json;
using Example.Shared.Models;
using Example.Shared.Services;

namespace Example.Client;

public class ProductService : ClientBase<Product>, IProductService
{
    private readonly HttpClient _http;

    public ProductService(HttpClient http) : base()
    {
        _http = http;
    }

    public Task<Product?> GetByNameAsync(string name, CancellationToken ct = default)
        => _http.GetFromJsonAsync<Product>($"api/products/by-name/{Uri.EscapeDataString(name)}", ct);
}
