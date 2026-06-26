using System.ComponentModel.DataAnnotations;

namespace AccesBlocWeb.Models
{
    public class CerereOferta
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Localitate { get; set; } = string.Empty;
        public string ServiciuSolicitat { get; set; } = string.Empty;
        public string TipImobil { get; set; } = string.Empty;
        public string Descriere { get; set; } = string.Empty;
        public string Buget { get; set; } = string.Empty;
        public string SursaInfo { get; set; } = string.Empty;
        public string Status { get; set; } = "Nouă";
        public DateTime DataTrimitere { get; set; } = DateTime.Now;
        public bool Citita { get; set; } = false;
    }
}
