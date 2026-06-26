using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class ComenziAdminModel : PageModel
    {
        private readonly AppDbContext _context;
        public ComenziAdminModel(AppDbContext context) { _context = context; }

        public List<Comanda> Comenzi { get; set; } = new();

        public async Task OnGetAsync()
        {
            Comenzi = await _context.Comenzi
                .OrderByDescending(c => c.DataComanda)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostStergeAsync(int id)
        {
            var comanda = await _context.Comenzi.FindAsync(id);
            if (comanda != null)
            {
                _context.Comenzi.Remove(comanda);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}