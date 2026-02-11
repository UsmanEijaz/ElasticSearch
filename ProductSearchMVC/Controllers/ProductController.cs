using Microsoft.AspNetCore.Mvc;
using ProductSearchMVC.Models;

public class ProductController : Controller
{
    private readonly ProductApiService _api;

    public ProductController(ProductApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(
        string search,
        decimal? minPrice,
        decimal? maxPrice)
    {
        var result = await _api.Search(new SearchRequestVm
        {
            Search = search,
            MinPrice = minPrice,
            MaxPrice = maxPrice
        });

        return View(result);
    }
}
