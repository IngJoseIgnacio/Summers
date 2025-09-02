using System.Text.Json;
using Microsoft.Extensions.Logging;
using OrderService.Application.Interfaces;
using Polly;
using Polly.Retry;

namespace OrderService.Infrastructure.Clients
{
    public class ProductServiceClient : IProductServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProductServiceClient> _logger;
        private readonly AsyncRetryPolicy _retryPolicy;

        public ProductServiceClient(HttpClient httpClient, ILogger<ProductServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            _retryPolicy = Policy
                .Handle<HttpRequestException>()
                .WaitAndRetryAsync(3, retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        }

        public async Task<ProductInfoDto?> GetProductByIdAsync(int productId)
        {
            return await _retryPolicy.ExecuteAsync(async () =>
            {
                try
                {
                    var response = await _httpClient.GetAsync($"api/products/{productId}");

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogWarning("Product service returned {StatusCode} for product {ProductId}",
                            response.StatusCode, productId);
                        return null;
                    }

                    var content = await response.Content.ReadAsStringAsync();
                    var product = JsonSerializer.Deserialize<ProductInfoDto>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return product;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error calling product service for product {ProductId}", productId);
                    throw;
                }
            });
        }
    }
}
