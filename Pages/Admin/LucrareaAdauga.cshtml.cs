using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class LucrareaAdaugaModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public LucrareaAdaugaModel(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public LucrareaRealizata Lucrare { get; set; } = new();

        public void OnGet()
        {
            Lucrare.Activa = true;
            Lucrare.An = DateTime.Now.Year;
        }

        public async Task<IActionResult> OnPostAsync(IFormFile? Imagine)
        {
            ModelState.Remove("Lucrare.ImagePath");
            if (!ModelState.IsValid) return Page();

            try
            {
                if (Imagine != null && Imagine.Length > 0)
                {
                    var wwwroot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                    var folder = Path.Combine(wwwroot, "image", "lucrari");
                    Directory.CreateDirectory(folder);
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Imagine.FileName);
                    var filePath = Path.Combine(folder, fileName);
                    using (var ms = new MemoryStream())
                    {
                        await Imagine.CopyToAsync(ms);
                        System.IO.File.WriteAllBytes(filePath, ms.ToArray());
                    }
                    Lucrare.ImagePath = "/image/lucrari/" + fileName;
                }

                Lucrare.DataAdaugare = DateTime.Now;
                _context.LucrariRealizate.Add(Lucrare);
                await _context.SaveChangesAsync();
                return RedirectToPage("/Admin/Lucrari", new { succes = true });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return Page();
            }
        }
    }
}