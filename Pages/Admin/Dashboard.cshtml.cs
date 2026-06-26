using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;
        public DashboardModel(AppDbContext context) { _context = context; }

        public int TotalCereri { get; set; }
        public int CereriNoi { get; set; }
        public int MesajeNecitite { get; set; }
        public int TotalLucrari { get; set; }
        public List<CerereOferta> CereriRecente { get; set; } = new();
        public List<MesajContact> MesajeRecente { get; set; } = new();

        public async Task OnGetAsync()
        {
            TotalCereri = await _context.CereriOferta.CountAsync();
            CereriNoi = await _context.CereriOferta.CountAsync(c => c.Status == "Nouă");
            MesajeNecitite = await _context.MesajeContact.CountAsync(m => !m.Citit);
            TotalLucrari = await _context.LucrariRealizate.CountAsync();
            CereriRecente = await _context.CereriOferta.OrderByDescending(c => c.DataTrimitere).Take(5).ToListAsync();
            MesajeRecente = await _context.MesajeContact.OrderByDescending(m => m.DataTrimitere).Take(5).ToListAsync();
        }
    }
}
