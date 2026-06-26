using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class ComandaDetaliiModel : PageModel
    {
        private readonly AppDbContext _context;
        public ComandaDetaliiModel(AppDbContext context) { _context = context; }

        public Comanda? Comanda { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Comanda = await _context.Comenzi
                .Include(c => c.Linii)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (Comanda == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostSchimbaStatusAsync(int id, string status)
        {
            var comanda = await _context.Comenzi.FindAsync(id);
            if (comanda != null)
            {
                comanda.Status = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage(new { id });
        }
    }
}