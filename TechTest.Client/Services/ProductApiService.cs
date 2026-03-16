using TechTest.Client.Models;

namespace TechTest.Client.Services;

public class ProductApiService
{
    private readonly HttpClient _httpClient;
    
    public ProductApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ProductResponse>> GetProductsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<IEnumerable<ProductResponse>>>("api/products");
        
        return response?.Success == true && response.Data != null 
            ? response.Data.ToList() 
            : new List<ProductResponse>();
    }

    public async Task<ApiResponse<DiscountResponse>?> ApplyDiscountAsync(Guid id, decimal discountPercentage)
    {
        var request = new ApplyDiscountRequest(discountPercentage);
        var response = await _httpClient.PostAsJsonAsync($"api/products/{id}/apply-discount", request);
        
        return await response.Content.ReadFromJsonAsync<ApiResponse<DiscountResponse>>();
    }

    public async Task<ApiResponse<UpdateProductPriceResponse>?> UpdatePriceAsync(Guid id, decimal newPrice)
    {
        var request = new UpdatePriceRequest(newPrice);
        var response = await _httpClient.PutAsJsonAsync($"api/products/{id}/update-price", request);
        
        return await response.Content.ReadFromJsonAsync<ApiResponse<UpdateProductPriceResponse>>();
    }
    
    public async Task<ApiResponse<ProductHistoryResponse>?> GetProductHistoryAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"api/products/{id}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<ApiResponse<ProductHistoryResponse>>();
        }
        return null;
    }
}