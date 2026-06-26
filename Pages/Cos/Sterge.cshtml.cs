using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AccesBlocWeb.Pages.Cos
{
    public class StergeModel : PageModel
    {
        public IActionResult OnGet(int produsId)
        {
            var cos = GetCos();
            if (cos.ContainsKey(produsId))
                cos.Remove(produsId);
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