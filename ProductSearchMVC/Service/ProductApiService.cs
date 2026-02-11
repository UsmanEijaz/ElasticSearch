using ProductSearchMVC.Models;

public class ProductApiService
{
    private readonly HttpClient _http;

    public ProductApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ProductVm>> Search(SearchRequestVm req)
    {
        var response = await _http.PostAsJsonAsync(
            "api/products/search", req);

        return await response.Content
            .ReadFromJsonAsync<List<ProductVm>>();
    }
}
