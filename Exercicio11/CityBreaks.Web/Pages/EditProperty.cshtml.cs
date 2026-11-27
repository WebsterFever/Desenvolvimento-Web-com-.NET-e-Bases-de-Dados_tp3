using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace CityBreaks.Web.Pages;
public class EditPropertyModel : PageModel
{
    private readonly CityBreaksContext _context;
    public EditPropertyModel(CityBreaksContext context) => _context = context;
    public Property Property { get; private set; } = null!;
    public SelectList Cities { get; private set; } = null!;
    private async Task LoadCitiesAsync() =>
        Cities = new SelectList(await _context.Cities.AsNoTracking().OrderBy(c => c.Name).ToListAsync(), "Id", "Name", Property.CityId);
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property is null || property.DeletedAt != null) return NotFound();
        Property = property;
        await LoadCitiesAsync();
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property is null || property.DeletedAt != null) return NotFound();
        Property = property;
        // Lista explícita de campos permitidos; Id nunca é atualizado.
        var updated = await TryUpdateModelAsync(Property, nameof(Property),
            p => p.Name, p => p.PricePerNight, p => p.CityId);
        if (string.IsNullOrWhiteSpace(Property.Name) || Property.Name.Length > 150)
            ModelState.AddModelError("Property.Name", "Informe um nome de até 150 caracteres.");
        if (Property.PricePerNight <= 0 || Property.PricePerNight > 999999999m)
            ModelState.AddModelError("Property.PricePerNight", "Informe um preço positivo válido.");
        if (!await _context.Cities.AnyAsync(c => c.Id == Property.CityId))
            ModelState.AddModelError("Property.CityId", "Selecione uma cidade válida.");
        if (!updated || !ModelState.IsValid)
        {
            await LoadCitiesAsync();
            return Page();
        }
        Property.Name = Property.Name.Trim();
        await _context.SaveChangesAsync();
        return RedirectToPage("/Index");
    }
}