using System.Net.Http.Json;

namespace OrderService.Services;

public class ProductServiceClient
{
    private readonly HttpClient _httpClient;

    public ProductServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<string>?> GetProductsAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<string>>("/api/products");
    }
}