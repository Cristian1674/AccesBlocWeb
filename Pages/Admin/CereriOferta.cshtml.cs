using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class CereriOfertaAdminModel : PageModel
    {
        private readonly AppDbContext _context;
        public CereriOfertaAdminModel(AppDbContext context) { _context = context; }

        public List<CerereOferta> Cereri { get; set; } = new();
        public string FiltruStatus { get; set; } = "";
        public int TotalCereri { get; set; }
        public int CereriNoi { get; set; }
        public int CereriInLucru { get; set; }
        public int CereriFinalizate { get; set; }

        public async Task OnGetAsync(string status = "")
        {
            FiltruStatus = status;
            TotalCereri = await _context.CereriOferta.CountAsync();
            CereriNoi = await _context.CereriOferta.CountAsync(c => c.Status == "Nouă" || c.Status == "NOUA" || c.Status == "Noua");
            CereriInLucru = await _context.CereriOferta.CountAsync(c => c.Status == "În Lucru" || c.Status == "IN LUCRU" || c.Status == "In Lucru");
            CereriFinalizate = await _context.CereriOferta.CountAsync(c => c.Status == "Finalizată" || c.Status == "FINALIZATA" || c.Status == "Finalizata");

            var query = _context.CereriOferta.AsQueryable();
            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status.ToLower() == status.ToLower());

            Cereri = await query.OrderByDescending(c => c.DataTrimitere).ToListAsync();
        }

        public async Task<IActionResult> OnPostStergeAsync(int id)
        {
            var cerere = await _context.CereriOferta.FindAsync(id);
            if (cerere != null)
            {
                _context.CereriOferta.Remove(cerere);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}