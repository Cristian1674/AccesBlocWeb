using System.ComponentModel.DataAnnotations;

namespace AccesBlocWeb.Models
{
    public class ContactModel
    {
        [Required(ErrorMessage = "Numele este obligatoriu")]
        [StringLength(100)]
        [Display(Name = "Nume și Prenume *")]
        public string Nume { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email-ul este obligatoriu")]
        [EmailAddress(ErrorMessage = "Adresa de email nu este validă")]
        [Display(Name = "Email *")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Numărul de telefon nu este valid")]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subiectul este obligatoriu")]
        [StringLength(200)]
        [Display(Name = "Subiect *")]
        public string Subiect { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesajul este obligatoriu")]
        [StringLength(2000)]
        [Display(Name = "Mesaj *")]
        public string Mesaj { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true",
            ErrorMessage = "Trebuie să fii de acord cu politica de confidențialitate")]
        public bool AccordGDPR { get; set; }
    }
}
