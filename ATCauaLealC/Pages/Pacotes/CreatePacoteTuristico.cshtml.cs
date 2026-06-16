using ATCauaLealC.Data;
using ATCauaLealC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATCauaLealC.Pages.Pacotes;

public class CreatePacoteTuristico : PageModel
{
    private readonly ATCauaLealCContext _context;

    public CreatePacoteTuristico(ATCauaLealCContext context)
    {
        _context = context;
    }

    [BindProperty] public PacoteTuristico PacoteTuristico { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.PacotesTuristicos.Add(PacoteTuristico);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Index");
    }
}
