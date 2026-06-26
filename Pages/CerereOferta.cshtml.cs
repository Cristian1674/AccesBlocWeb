using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using AccesBlocWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AccesBlocWeb.Pages
{
    public class CerereOfertaPageModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly EmailService _email;

        public CerereOfertaPageModel(AppDbContext context, EmailService email)
        {
            _context = context;
            _email = email;
        }

        [BindProperty]
        public CerereOfertaModel Cerere { get; set; } = new();

        public bool TrimisSucces { get; set; } = false;

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var cerereDb = new CerereOferta
            {
                Nume = Cerere.Nume,
                Telefon = Cerere.Telefon,
                Email = Cerere.Email,
                Localitate = Cerere.Localitate,
                ServiciuSolicitat = Cerere.ServiciuSolicitat,
                TipImobil = Cerere.TipImobil,
                Descriere = Cerere.Descriere,
                Buget = Cerere.Buget,
                SursaInfo = Cerere.SursaInfo,
                Status = "Nouă",
                DataTrimitere = DateTime.Now,
                Citita = false
            };

            _context.CereriOferta.Add(cerereDb);
            await _context.SaveChangesAsync();

            try
            {
                var continut = $@"
                <h2 style='color:#0d47a1;'>Cerere Nouă de Ofertă!</h2>
                <table style='font-family:Arial;font-size:14px;border-collapse:collapse;width:100%;'>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Nume:</td><td style='padding:8px;'>{Cerere.Nume}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Telefon:</td><td style='padding:8px;'>{Cerere.Telefon}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Email:</td><td style='padding:8px;'>{Cerere.Email}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Localitate:</td><td style='padding:8px;'>{Cerere.Localitate}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Serviciu:</td><td style='padding:8px;'>{Cerere.ServiciuSolicitat}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Tip Imobil:</td><td style='padding:8px;'>{Cerere.TipImobil}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Buget:</td><td style='padding:8px;'>{Cerere.Buget}</td></tr>
                    <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Descriere:</td><td style='padding:8px;'>{Cerere.Descriere}</td></tr>
                </table>
                <p style='color:#64748b;font-size:12px;margin-top:16px;'>Acces Bloc SRL — Notificare automată</p>";

                await _email.TrimiteNotificare("🔔 Cerere Nouă de Ofertă — Acces Bloc", continut);
            }
            catch { }

            TrimisSucces = true;
            return Page();
        }
    }
}