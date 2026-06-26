using System.ComponentModel.DataAnnotations;

namespace AccesBlocWeb.Models
{
    public class LucrareaRealizata
    {
        public int Id { get; set; }

        [Required]
        public string Titlu { get; set; } = string.Empty;

        [Required]
        public string Categorie { get; set; } = string.Empty;

        public string Localitate { get; set; } = string.Empty;
        public string Descriere { get; set; } = string.Empty;
        public int An { get; set; } = DateTime.Now.Year;
        public string? ImagePath { get; set; }
        public string TagUri { get; set; } = string.Empty;
        public bool Activa { get; set; } = true;
        public DateTime DataAdaugare { get; set; } = DateTime.Now;
    }
}
