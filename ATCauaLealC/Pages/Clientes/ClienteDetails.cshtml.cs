using ATCauaLealC.Data;
using ATCauaLealC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ATCauaLealC.Pages.Clientes;

public class ClienteDetails : PageModel
{
    private readonly ATCauaLealCContext _context;

    public ClienteDetails(ATCauaLealCContext context)
    {
        _context = context;
    }

    public Cliente? Cliente { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        Cliente = await _context.Clientes
            .FirstOrDefaultAsync(cliente => cliente.Id == id && !cliente.IsDeleted);

        if (Cliente == null)
        {
            return NotFound();
        }

        return Page();
    }
}
