using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class ProdusEditeazaModel : PageModel
    {
        private readonly AppDbContext _context;
        public ProdusEditeazaModel(AppDbContext context) { _context = context; }

        [BindProperty]
        public Produs? Produs { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Produs = await _context.Produse.FindAsync(id);
            if (Produs == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Produs.ImagePath");
            if (!ModelState.IsValid || Produs == null) return Page();

            var produsDb = await _context.Produse.FindAsync(Produs.Id);
            if (produsDb == null) return NotFound();

            produsDb.Nume = Produs.Nume;
            produsDb.Categorie = Produs.Categorie;
            produsDb.Pret = Produs.Pret;
            produsDb.Stoc = Produs.Stoc;
            produsDb.Descriere = Produs.Descriere;
            produsDb.Activ = Produs.Activ;

            var imagine = Request.Form.Files.GetFile("Imagine");
            if (imagine != null && imagine.Length > 0)
            {
                var wwwroot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var folder = Path.Combine(wwwroot, "image", "produse");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imagine.FileName);
                var filePath = Path.Combine(folder, fileName);
                using (var ms = new MemoryStream())
                {
                    await imagine.CopyToAsync(ms);
                    System.IO.File.WriteAllBytes(filePath, ms.ToArray());
                }
                produsDb.ImagePath = "/image/produse/" + fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("/Admin/Produse");
        }
    }
}