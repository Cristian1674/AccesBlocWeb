using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class LucrareaEditeazaModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public LucrareaEditeazaModel(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public LucrareaRealizata? Lucrare { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Lucrare = await _context.LucrariRealizate.FindAsync(id);
            if (Lucrare == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(IFormFile? Imagine)
        {
            ModelState.Remove("Imagine");
            ModelState.Remove("Lucrare.ImagePath");
            ModelState.Remove("Lucrare.DataAdaugare");

            if (!ModelState.IsValid || Lucrare == null) return Page();

            var lucrareDb = await _context.LucrariRealizate.FindAsync(Lucrare.Id);
            if (lucrareDb == null) return NotFound();

            lucrareDb.Titlu = Lucrare.Titlu;
            lucrareDb.Categorie = Lucrare.Categorie;
            lucrareDb.Localitate = Lucrare.Localitate;
            lucrareDb.Descriere = Lucrare.Descriere;
            lucrareDb.An = Lucrare.An;
            lucrareDb.TagUri = Lucrare.TagUri;
            lucrareDb.Activa = Lucrare.Activa;

            if (Imagine != null && Imagine.Length > 0)
            {
                if (!string.IsNullOrEmpty(lucrareDb.ImagePath))
                {
                    var wwwrootOld = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                    var oldPath = Path.Combine(wwwrootOld, lucrareDb.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }
                var wwwroot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var folder = Path.Combine(wwwroot, "image", "lucrari");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Imagine.FileName);
                var filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await Imagine.CopyToAsync(stream);
                lucrareDb.ImagePath = "/image/lucrari/" + fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("/Admin/Lucrari", new { succes = true });
        }
    }
}
