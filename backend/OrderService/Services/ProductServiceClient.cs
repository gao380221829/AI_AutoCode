using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace OrderService.Services;

public class ProductServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public ProductServiceClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<bool> UpdateProductStockAsync(int productId, int quantity)
    {
        var url = $"{_configuration["ProductService:Url"]}/api/products/{productId}/stock";
        var content = new StringContent(quantity.ToString(), System.Text.Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync(url, content);
        return response.IsSuccessStatusCode;
    }
}
