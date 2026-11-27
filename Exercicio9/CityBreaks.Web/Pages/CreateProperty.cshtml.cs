using System.ComponentModel.DataAnnotations;
using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages;

public class CreatePropertyModel : PageModel
{
    private readonly CityBreaksContext _context;
    public CreatePropertyModel(CityBreaksContext context) => _context = context;

    [BindProperty]
    public PropertyInput Input { get; set; } = new();
    public SelectList Cities { get; private set; } = null!;

    public class PropertyInput
    {
        [Required(ErrorMessage = "Informe o nome.")]
        [StringLength(150)]
        [Display(Name = "Nome da propriedade")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Informe um preço positivo.")]
        [Display(Name = "Preço por noite")]
        public decimal PricePerNight { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma cidade.")]
        [Display(Name = "Cidade")]
        public int CityId { get; set; }
    }

    private async Task LoadCitiesAsync()
    {
        var cities = await _context.Cities.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        Cities = new SelectList(cities, "Id", "Name", Input.CityId);
    }

    public async Task OnGetAsync() => await LoadCitiesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await _context.Cities.AnyAsync(c => c.Id == Input.CityId))
            ModelState.AddModelError("Input.CityId", "Cidade inválida.");

        if (!ModelState.IsValid)
        {
            await LoadCitiesAsync();
            return Page();
        }

        var property = new Property
        {
            Name = Input.Name.Trim(),
            PricePerNight = Input.PricePerNight,
            CityId = Input.CityId
        };

        await _context.Properties.AddAsync(property);
        await _context.SaveChangesAsync();
        return RedirectToPage("/Index");
    }
}
