using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using AccesBlocWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AccesBlocWeb.Pages
{
    public class ContactPageModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly EmailService _email;

        public ContactPageModel(AppDbContext context, EmailService email)
        {
            _context = context;
            _email = email;
        }

        [BindProperty]
        public ContactModel Contact { get; set; } = new();

        public bool TrimisSucces { get; set; } = false;

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var mesajDb = new MesajContact
            {
                Nume = Contact.Nume,
                Email = Contact.Email,
                Telefon = Contact.Telefon,
                Subiect = Contact.Subiect,
                Mesaj = Contact.Mesaj,
                DataTrimitere = DateTime.Now,
                Citit = false
            };

            _context.MesajeContact.Add(mesajDb);
            await _context.SaveChangesAsync();

            try
            {
                var continut = $@"
                <h2 style='color:#0d47a1;'>Mesaj Nou de Contact!</h2>
                <table style='font-family:Arial;font-size:14px;border-collapse:collapse;width:100%;'>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Nume:</td><td style='padding:8px;'>{Contact.Nume}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Email:</td><td style='padding:8px;'>{Contact.Email}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Telefon:</td><td style='padding:8px;'>{Contact.Telefon}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Subiect:</td><td style='padding:8px;'>{Contact.Subiect}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Mesaj:</td><td style='padding:8px;'>{Contact.Mesaj}</td></tr>
                </table>
                <p style='color:#64748b;font-size:12px;margin-top:16px;'>Acces Bloc SRL — Notificare automată</p>";

                await _email.TrimiteNotificare("📩 Mesaj Nou de Contact — Acces Bloc", continut);
            }
            catch { }

            TrimisSucces = true;
            return Page();
        }
    }
}