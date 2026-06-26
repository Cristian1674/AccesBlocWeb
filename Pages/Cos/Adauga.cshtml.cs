using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AccesBlocWeb.Pages.Cos
{
    public class AdaugaModel : PageModel
    {
        public IActionResult OnGet(int produsId, int cantitate = 1)
        {
            var cos = GetCos();

            if (cos.ContainsKey(produsId))
            {
                cos[produsId] += cantitate;
                if (cos[produsId] <= 0)
                    cos.Remove(produsId);
            }
            else if (cantitate > 0)
            {
                cos[produsId] = cantitate;
            }

            SaveCos(cos);
            return RedirectToPage("/Cos/Index");
        }

        private Dictionary<int, int> GetCos()
        {
            var cosJson = HttpContext.Session.GetString("Cos");
            if (string.IsNullOrEmpty(cosJson))
                return new Dictionary<int, int>();
            return JsonSerializer.Deserialize<Dictionary<int, int>>(cosJson) ?? new();
        }

        private void SaveCos(Dictionary<int, int> cos)
        {
            HttpContext.Session.SetString("Cos", JsonSerializer.Serialize(cos));
        }
    }
}