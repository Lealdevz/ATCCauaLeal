using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ATCauaLealC.Data;
using ATCauaLealC.Models;

namespace ATCauaLealC.Pages_ClientesCrud
{
    public class DetailsModel : PageModel
    {
        private readonly ATCauaLealC.Data.ATCauaLealCContext _context;

        public DetailsModel(ATCauaLealC.Data.ATCauaLealCContext context)
        {
            _context = context;
        }

        public Cliente Cliente { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FirstOrDefaultAsync(m => m.Id == id);

            if (cliente is not null)
            {
                Cliente = cliente;

                return Page();
            }

            return NotFound();
        }
    }
}
