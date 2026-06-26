namespace AccesBlocWeb.Models
{
    public class Comanda
    {
        public int Id { get; set; }
        public string Nume { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string Adresa { get; set; } = "";
        public string Oras { get; set; } = "";
        public string MetodaPlata { get; set; } = "";
        public string Status { get; set; } = "Noua";
        public decimal Total { get; set; }
        public DateTime DataComanda { get; set; } = DateTime.Now;
        public string? StripePaymentId { get; set; }
        public List<LinieComanda> Linii { get; set; } = new();
    }

    public class LinieComanda
    {
        public int Id { get; set; }
        public int ComandaId { get; set; }
        public Comanda? Comanda { get; set; }
        public int ProdusId { get; set; }
        public Produs? Produs { get; set; }
        public string NumeProdus { get; set; } = "";
        public decimal PretUnitar { get; set; }
        public int Cantitate { get; set; }
        public string? ImagePath { get; set; }
        public string? Nume { get; set; }
        public decimal Total => PretUnitar * Cantitate;
    }
}