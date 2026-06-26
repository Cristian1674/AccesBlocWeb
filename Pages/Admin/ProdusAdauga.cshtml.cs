using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AccesBlocWeb.Pages.Admin
{
    [Authorize]
    public class ProdusAdaugaModel : PageModel
    {
        private readonly AppDbContext _context;
        public ProdusAdaugaModel(AppDbContext context) { _context = context; }

        [BindProperty]
        public Produs Produs { get; set; } = new();

        public void OnGet() { Produs.Activ = true; }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Produs.ImagePath");
            if (!ModelState.IsValid) return Page();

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
                Produs.ImagePath = "/image/produse/" + fileName;
            }

            Produs.DataAdaugare = DateTime.Now;
            _context.Produse.Add(Produs);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Produse");
        }
    }
}