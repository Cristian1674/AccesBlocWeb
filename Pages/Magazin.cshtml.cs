using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Pages
{
    public class MagazinModel : PageModel
    {
        private readonly AppDbContext _context;
        public MagazinModel(AppDbContext context) { _context = context; }

        public List<Produs> Produse { get; set; } = new();
        public string Categorie { get; set; } = "";

        public async Task OnGetAsync(string categorie = "")
        {
            Categorie = categorie;
            var query = _context.Produse.Where(p => p.Activ);
            if (!string.IsNullOrEmpty(categorie))
                query = query.Where(p => p.Categorie == categorie);
            Produse = await query.OrderByDescending(p => p.DataAdaugare).ToListAsync();
        }
    }
}