using Microsoft.EntityFrameworkCore;
using PesajeInteligente.Models;

namespace PesajeInteligente.Data
{
    public class PesajeInteligenteContext : DbContext
    {
        public DbSet<Empresa> Empresas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configurar la conexión a SQL Server
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=PesajeInteligente;Trusted_Connection=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuraciones adicionales del modelo
            modelBuilder.Entity<Empresa>(entity =>
            {
                entity.HasKey(e => e.EmpresaID);
                entity.Property(e => e.Nombre).IsRequired();
                entity.Property(e => e.Codigo).IsRequired();
                entity.HasIndex(e => e.Codigo).IsUnique();
            });

            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries<Empresa>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.FechaCreacion = DateTime.Now;
                }
                entry.Entity.FechaUltimaModificacion = DateTime.Now;
            }
        }
    }
}
