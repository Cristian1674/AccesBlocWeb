using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AccesBlocWeb.Pages.Cos
{
    public class IndexModel : PageModel
    {
        private readonly Data.AppDbContext _context;
        public IndexModel(Data.AppDbContext context) { _context = context; }

        public List<LinieComanda> Produse { get; set; } = new();
        public decimal Total { get; set; }

        public async Task OnGetAsync()
        {
            var cos = GetCos();
            foreach (var item in cos)
            {
                var produs = await _context.Produse.FindAsync(item.Key);
                if (produs != null)
                {
                    Produse.Add(new LinieComanda
                    {
                        ProdusId = produs.Id,
                        NumeProdus = produs.Nume,
                        PretUnitar = produs.Pret,
                        Cantitate = item.Value,
                        ImagePath = produs.ImagePath
                    });
                }
            }
            Total = Produse.Sum(p => p.Total);
        }

        private Dictionary<int, int> GetCos()
        {
            var cosJson = HttpContext.Session.GetString("Cos");
            if (string.IsNullOrEmpty(cosJson))
                return new Dictionary<int, int>();
            return JsonSerializer.Deserialize<Dictionary<int, int>>(cosJson) ?? new();
        }
    }
}