using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages
{
    public class LucrariRealizateModel : PageModel
    {
        private readonly AppDbContext _context;

        public LucrariRealizateModel(AppDbContext context)
        {
            _context = context;
        }

        public List<LucrareaRealizata> Lucrari { get; set; } = new();

        public async Task OnGetAsync()
        {
            Lucrari = await _context.LucrariRealizate
                .Where(l => l.Activa)
                .OrderByDescending(l => l.An)
                .ToListAsync();
        }
    }
}
