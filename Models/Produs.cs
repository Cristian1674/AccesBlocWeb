namespace AccesBlocWeb.Models
{
    public class Produs
    {
        public int Id { get; set; }
        public string Nume { get; set; } = "";
        public string Descriere { get; set; } = "";
        public decimal Pret { get; set; }
        public int Stoc { get; set; }
        public string Categorie { get; set; } = "";
        public string? ImagePath { get; set; }
        public bool Activ { get; set; } = true;
        public DateTime DataAdaugare { get; set; } = DateTime.Now;
    }
}