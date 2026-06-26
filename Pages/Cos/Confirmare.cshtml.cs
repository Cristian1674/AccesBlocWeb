using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages.Cos
{
    public class ConfirmareModel : PageModel
    {
        private readonly AppDbContext _context;
        public ConfirmareModel(AppDbContext context) { _context = context; }

        public Comanda? Comanda { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Comanda = await _context.Comenzi
                .Include(c => c.Linii)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (Comanda == null) return NotFound();
            return Page();
        }
    }
}