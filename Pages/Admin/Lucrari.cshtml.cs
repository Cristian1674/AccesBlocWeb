using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class LucrariModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public LucrariModel(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public List<LucrareaRealizata> Lucrari { get; set; } = new();
        public bool Succes { get; set; } = false;

        public async Task OnGetAsync(bool succes = false)
        {
            Succes = succes;
            Lucrari = await _context.LucrariRealizate.OrderByDescending(l => l.DataAdaugare).ToListAsync();
        }

        public async Task<IActionResult> OnPostToggleActivaAsync(int id)
        {
            var lucrare = await _context.LucrariRealizate.FindAsync(id);
            if (lucrare != null) { lucrare.Activa = !lucrare.Activa; await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostStergeAsync(int id)
        {
            var lucrare = await _context.LucrariRealizate.FindAsync(id);
            if (lucrare != null)
            {
                if (!string.IsNullOrEmpty(lucrare.ImagePath))
                {
                    var imagePath = Path.Combine(_env.WebRootPath, lucrare.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath)) System.IO.File.Delete(imagePath);
                }
                _context.LucrariRealizate.Remove(lucrare);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
