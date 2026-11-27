using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CityBreaks.Web.Pages;
public class DeletePropertyModel : PageModel
{
    private readonly CityBreaksContext _context;
    private readonly IPropertyService _service;
    public DeletePropertyModel(CityBreaksContext context, IPropertyService service)
    { _context = context; _service = service; }
    public Property Property { get; private set; } = null!;
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property is null || property.DeletedAt != null) return NotFound();
        Property = property;
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!await _service.DeleteAsync(id)) return NotFound();
        return RedirectToPage("/Index");
    }
}