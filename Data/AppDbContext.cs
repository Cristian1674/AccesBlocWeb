using AccesBlocWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace AccesBlocWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<CerereOferta> CereriOferta { get; set; }
        public DbSet<MesajContact> MesajeContact { get; set; }
        public DbSet<LucrareaRealizata> LucrariRealizate { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<Produs> Produse { get; set; }
        public DbSet<Comanda> Comenzi { get; set; }
        public DbSet<LinieComanda> LiniiComanda { get; set; }
    }
}