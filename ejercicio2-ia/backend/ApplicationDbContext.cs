using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Proceso> Procesos { get; set; }
        public DbSet<Subproceso> Subprocesos { get; set; }
        public DbSet<CasoUso> CasosUso { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Proceso>(entity =>
            {
                entity.HasKey(e => e.IdProceso);
                entity.Property(e => e.IdProceso).ValueGeneratedOnAdd();
                entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
            });

            modelBuilder.Entity<Subproceso>(entity =>
            {
                entity.HasKey(e => e.IdSubproceso);
                entity.Property(e => e.IdSubproceso).ValueGeneratedOnAdd();
                entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
                entity.HasOne(e => e.Proceso)
                      .WithMany(p => p.Subprocesos)
                      .HasForeignKey(e => e.IdProceso)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CasoUso>(entity =>
            {
                entity.HasKey(e => e.IdCasoUso);
                entity.Property(e => e.IdCasoUso).ValueGeneratedOnAdd();
                entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
                entity.HasOne(e => e.Subproceso)
                      .WithMany(s => s.CasosUso)
                      .HasForeignKey(e => e.IdSubproceso)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}

