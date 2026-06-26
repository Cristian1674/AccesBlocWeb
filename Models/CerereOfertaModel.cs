using System.ComponentModel.DataAnnotations;

namespace AccesBlocWeb.Models
{
    public class CerereOfertaModel
    {
        [Required(ErrorMessage = "Numele este obligatoriu")]
        [StringLength(100)]
        [Display(Name = "Nume și Prenume *")]
        public string Nume { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefonul este obligatoriu")]
        [Phone(ErrorMessage = "Numărul de telefon nu este valid")]
        [Display(Name = "Telefon *")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email-ul este obligatoriu")]
        [EmailAddress(ErrorMessage = "Adresa de email nu este validă")]
        [Display(Name = "Email *")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Localitate")]
        [StringLength(100)]
        public string Localitate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selectați cel puțin un serviciu")]
        [Display(Name = "Serviciu solicitat *")]
        public string ServiciuSolicitat { get; set; } = string.Empty;

        [Display(Name = "Tip imobil")]
        public string TipImobil { get; set; } = string.Empty;

        [Display(Name = "Descriere cerință")]
        [StringLength(2000)]
        public string Descriere { get; set; } = string.Empty;

        [Display(Name = "Buget estimat")]
        public string Buget { get; set; } = string.Empty;

        [Display(Name = "Cum ai aflat de noi?")]
        public string SursaInfo { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true",
            ErrorMessage = "Trebuie să fii de acord cu politica de confidențialitate")]
        public bool AccordGDPR { get; set; }
    }
}
