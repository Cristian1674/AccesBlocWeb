using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class MesajeContactModel : PageModel
    {
        private readonly AppDbContext _context;
        public MesajeContactModel(AppDbContext context) { _context = context; }

        public List<MesajContact> Mesaje { get; set; } = new();

        public async Task OnGetAsync()
        {
            Mesaje = await _context.MesajeContact.OrderByDescending(m => m.DataTrimitere).ToListAsync();
        }

        public async Task<IActionResult> OnPostMarcheazaCititAsync(int id)
        {
            var mesaj = await _context.MesajeContact.FindAsync(id);
            if (mesaj != null) { mesaj.Citit = true; await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostStergeAsync(int id)
        {
            var mesaj = await _context.MesajeContact.FindAsync(id);
            if (mesaj != null) { _context.MesajeContact.Remove(mesaj); await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }
    }
}
