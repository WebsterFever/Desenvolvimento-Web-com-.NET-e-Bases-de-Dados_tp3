using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CityBreaks.Web.Pages;
public class FilterPropertiesModel : PageModel
{
    private readonly IPropertyService _service;
    public FilterPropertiesModel(IPropertyService service) => _service = service;
    [BindProperty(SupportsGet = true)] public decimal? MinPrice { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? MaxPrice { get; set; }
    [BindProperty(SupportsGet = true)] public string? CityName { get; set; }
    [BindProperty(SupportsGet = true)] public string? PropertyName { get; set; }
    public List<Property> Results { get; private set; } = new();
    public async Task OnGetAsync()
    {
        if (MinPrice < 0 || MaxPrice < 0)
            ModelState.AddModelError("", "Os preços não podem ser negativos.");
        if (MinPrice.HasValue && MaxPrice.HasValue && MinPrice > MaxPrice)
            ModelState.AddModelError("", "O preço mínimo não pode superar o máximo.");
        if (ModelState.IsValid)
            Results = await _service.GetFilteredAsync(MinPrice, MaxPrice, CityName, PropertyName);
    }
}