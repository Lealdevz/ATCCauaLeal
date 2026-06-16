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
    public class IndexModel : PageModel
    {
        private readonly ATCauaLealC.Data.ATCauaLealCContext _context;

        public IndexModel(ATCauaLealC.Data.ATCauaLealCContext context)
        {
            _context = context;
        }

        public IList<Cliente> Cliente { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Cliente = await _context.Clientes
                .Where(c => !c.IsDeleted)
                .ToListAsync();
        }
    }
}
