using ATCauaLealC.Data;
using ATCauaLealC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ATCauaLealC.Pages.Clientes;

public class CreateCliente : PageModel
{
    private readonly ATCauaLealCContext _context;

    public CreateCliente(ATCauaLealCContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public IList<Cliente> Clientes { get; set; } = new List<Cliente>();

    public async Task OnGetAsync()
    {
        Clientes = await _context.Clientes
            .Where(cliente => !cliente.IsDeleted)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Clientes = await _context.Clientes
                .Where(cliente => !cliente.IsDeleted)
                .ToListAsync();

            return Page();
        }

        _context.Clientes.Add(Cliente);
        await _context.SaveChangesAsync();

        return RedirectToPage();
    }
}
