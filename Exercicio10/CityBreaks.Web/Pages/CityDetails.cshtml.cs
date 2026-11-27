using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CityBreaks.Web.Pages;
public class CityDetailsModel : PageModel
{
    private readonly ICityService _cityService;
    public CityDetailsModel(ICityService cityService) => _cityService = cityService;
    public City City { get; private set; } = null!;
    public async Task<IActionResult> OnGetAsync(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest("Informe o nome da cidade.");
        var city = await _cityService.GetByNameAsync(name);
        if (city is null)
            return NotFound("Cidade não encontrada.");
        City = city;
        return Page();
    }
}
