using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class CerereDetaliiModel : PageModel
    {
        private readonly AppDbContext _context;
        public CerereDetaliiModel(AppDbContext context) { _context = context; }

        public CerereOferta? Cerere { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Cerere = await _context.CereriOferta.FindAsync(id);
            if (Cerere != null && !Cerere.Citita)
            {
                Cerere.Citita = true;
                await _context.SaveChangesAsync();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostSchimbaStatusAsync(int id, string status)
        {
            var cerere = await _context.CereriOferta.FindAsync(id);
            if (cerere != null)
            {
                cerere.Status = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage(new { id });
        }
    }
}