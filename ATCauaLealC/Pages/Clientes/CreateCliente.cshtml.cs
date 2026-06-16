using ATCauaLealC.Data;
using ATCauaLealC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATCauaLealC.Pages.Clientes;

public class CreateCliente : PageModel
{
    private readonly ATCauaLealCContext _context;

    public CreateCliente(ATCauaLealCContext context)
    {
        _context = context;
    }

    [BindProperty] public Cliente Cliente { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Clientes.Add(Cliente);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Index");
    }
}
