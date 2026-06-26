using AccesBlocWeb.Data;
using AccesBlocWeb.Models;
using AccesBlocWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Stripe;
using System.Text.Json;

namespace AccesBlocWeb.Pages.Cos
{
    public class CheckoutModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly EmailService _email;

        public CheckoutModel(AppDbContext context, IConfiguration config, EmailService email)
        {
            _context = context;
            _config = config;
            _email = email;
        }

        [BindProperty]
        public Comanda Comanda { get; set; } = new();
        public List<LinieComanda> Produse { get; set; } = new();
        public decimal Total { get; set; }
        public string StripePublishableKey { get; set; } = "";

        public async Task OnGetAsync()
        {
            StripePublishableKey = _config["Stripe:PublishableKey"] ?? "";
            await IncarcaCos();
        }

        public async Task<IActionResult> OnPostAsync(string stripeToken)
        {
            await IncarcaCos();

            ModelState.Clear();

            if (string.IsNullOrEmpty(Comanda.Nume))
                ModelState.AddModelError("Comanda.Nume", "Numele este obligatoriu");
            if (string.IsNullOrEmpty(Comanda.Telefon))
                ModelState.AddModelError("Comanda.Telefon", "Telefonul este obligatoriu");
            if (string.IsNullOrEmpty(Comanda.Email))
                ModelState.AddModelError("Comanda.Email", "Emailul este obligatoriu");
            if (string.IsNullOrEmpty(Comanda.Oras))
                ModelState.AddModelError("Comanda.Oras", "Orașul este obligatoriu");
            if (string.IsNullOrEmpty(Comanda.Adresa))
                ModelState.AddModelError("Comanda.Adresa", "Adresa este obligatorie");

            if (!ModelState.IsValid)
            {
                StripePublishableKey = _config["Stripe:PublishableKey"] ?? "";
                return Page();
            }

            try
            {
                if (Comanda.MetodaPlata == "Card" && !string.IsNullOrEmpty(stripeToken))
                {
                    var options = new ChargeCreateOptions
                    {
                        Amount = (long)(Total * 100),
                        Currency = "ron",
                        Description = "Comanda Acces Bloc SRL",
                        Source = stripeToken,
                    };
                    var service = new ChargeService();
                    var charge = await service.CreateAsync(options);
                    Comanda.StripePaymentId = charge.Id;
                }

                Comanda.Total = Total;
                Comanda.Status = "Noua";
                Comanda.DataComanda = DateTime.Now;
                Comanda.MetodaPlata = Comanda.MetodaPlata ?? "Cash";

                foreach (var item in Produse)
                {
                    Comanda.Linii.Add(new LinieComanda
                    {
                        ProdusId = item.ProdusId,
                        NumeProdus = item.NumeProdus,
                        PretUnitar = item.PretUnitar,
                        Cantitate = item.Cantitate
                    });

                    var produs = await _context.Produse.FindAsync(item.ProdusId);
                    if (produs != null)
                        produs.Stoc -= item.Cantitate;
                }

                _context.Comenzi.Add(Comanda);
                await _context.SaveChangesAsync();

                HttpContext.Session.Remove("Cos");

                try
                {
                    var continut = $@"
                    <h2 style='color:#0d47a1;'>Comandă Nouă!</h2>
                    <table style='font-family:Arial;font-size:14px;border-collapse:collapse;width:100%;'>
                        <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Nume:</td><td style='padding:8px;'>{Comanda.Nume}</td></tr>
                        <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Telefon:</td><td style='padding:8px;'>{Comanda.Telefon}</td></tr>
                        <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Email:</td><td style='padding:8px;'>{Comanda.Email}</td></tr>
                        <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Adresă:</td><td style='padding:8px;'>{Comanda.Adresa}, {Comanda.Oras}</td></tr>
                        <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Metodă Plată:</td><td style='padding:8px;'>{Comanda.MetodaPlata}</td></tr>
                        <tr><td style='padding:8px;background:#f8fafc;font-weight:bold;'>Total:</td><td style='padding:8px;font-size:1.2rem;color:#0d47a1;'>{Comanda.Total.ToString("N2")} RON</td></tr>
                    </table>
                    <p style='color:#64748b;font-size:12px;margin-top:16px;'>Acces Bloc SRL — Notificare automată</p>";

                    await _email.TrimiteNotificare("🛒 Comandă Nouă — Acces Bloc", continut);
                }
                catch { }

                return RedirectToPage("/Cos/Confirmare", new { id = Comanda.Id });
            }
            catch (Exception ex)
            {
                StripePublishableKey = _config["Stripe:PublishableKey"] ?? "";
                ModelState.AddModelError("", "Eroare: " + ex.Message);
                return Page();
            }
        }

        private async Task IncarcaCos()
        {
            var cosJson = HttpContext.Session.GetString("Cos");
            if (string.IsNullOrEmpty(cosJson)) return;
            var cos = JsonSerializer.Deserialize<Dictionary<int, int>>(cosJson) ?? new();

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
    }
}