namespace AccesBlocWeb.Models
{
    public class MesajContact
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Subiect { get; set; } = string.Empty;
        public string Mesaj { get; set; } = string.Empty;
        public DateTime DataTrimitere { get; set; } = DateTime.Now;
        public bool Citit { get; set; } = false;
    }
}
