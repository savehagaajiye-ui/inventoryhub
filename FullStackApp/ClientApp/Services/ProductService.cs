using System.Text.Json;
using ClientApp.Models;

namespace ClientApp.Services;

/// <summary>
/// Copilot-assisted front-end service (Activities 1, 2, and 4).
/// Centralizes API calls, handles errors/timeouts, and caches results to avoid redundant requests.
/// </summary>
public class ProductService
{
    private readonly HttpClient _httpClient;
    private readonly SemaphoreSlim _fetchLock = new(1, 1);
    private Product[]? _cachedProducts;

    public ProductService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public string? LastError { get; private set; }

    public async Task<Product[]?> GetProductsAsync(bool forceRefresh = false)
    {
        if (!forceRefresh && _cachedProducts is not null)
        {
            return _cachedProducts;
        }

        await _fetchLock.WaitAsync();
        try
        {
            if (!forceRefresh && _cachedProducts is not null)
            {
                return _cachedProducts;
            }

            LastError = null;

            // Activity 2: Route updated from /api/products to /api/productlist.
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var response = await _httpClient.GetAsync("/api/productlist", timeout.Token);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(timeout.Token);

            // Activity 2: Copilot suggested try/catch around deserialization for malformed JSON.
            _cachedProducts = JsonSerializer.Deserialize<Product[]>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return _cachedProducts;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            Console.WriteLine($"Error: {ex.Message}");
            return null;
        }
        finally
        {
            _fetchLock.Release();
        }
    }
}
