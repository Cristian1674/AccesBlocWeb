using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AccesBlocWeb.Pages
{
    public class ProdusModel : PageModel
    {
        private readonly AppDbContext _context;
        public ProdusModel(AppDbContext context) { _context = context; }

        public Produs? Produs { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Produs = await _context.Produse.FindAsync(id);
            if (Produs == null || !Produs.Activ) return NotFound();
            return Page();
        }
    }
}