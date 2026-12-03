using APICalcu.Modelos;
using Microsoft.EntityFrameworkCore;

namespace APICalcu
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<HistorialConversiones> HistorialConversiones { get; set; } = null!;

        public DbSet<BitacoraError> BitacoraErrores { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HistorialConversiones>().ToTable("HistorialConversiones").HasKey(h => h.Id);
            modelBuilder.Entity<BitacoraError>().ToTable("BitacoraErrores").HasKey(b => b.Id);
        }
    }
}
