using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class ProduseAdminModel : PageModel
    {
        private readonly AppDbContext _context;
        public ProduseAdminModel(AppDbContext context) { _context = context; }

        public List<Produs> Produse { get; set; } = new();

        public async Task OnGetAsync()
        {
            Produse = await _context.Produse
                .OrderByDescending(p => p.DataAdaugare)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostStergeAsync(int id)
        {
            var produs = await _context.Produse.FindAsync(id);
            if (produs != null)
            {
                _context.Produse.Remove(produs);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}