using AlquilerGestion.Models;
using Microsoft.EntityFrameworkCore;

namespace AlquilerGestion.data
{
    public class BD : DbContext
    {
        public BD(DbContextOptions<BD> options)
            : base(options)
        {
        }

        // =====================================
        // TABLAS DE LA BASE DE DATOS
        // =====================================

        public DbSet<usuario> usuarios { get; set; }
        public DbSet<cuarto> cuartos { get; set; }
        public DbSet<pago> pagos { get; set; }

        // =====================================
        // CONFIGURACIÓN DE RELACIONES
        // =====================================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. USUARIO (Administrador) -> CUARTOS (1:N)
            modelBuilder.Entity<cuarto>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.cuartos)
                .HasForeignKey(c => c.idPrincipal)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. CUARTO -> RESIDENTE / INQUILINO (1 usuario puede ocupar N cuartos)
            // Ajusta la propiedad de navegación y FK según tu modelo cuarto:
            modelBuilder.Entity<cuarto>()
                .HasOne<usuario>()
                .WithMany()
                .HasForeignKey(c => c.idInquilino)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // 3. PAGO -> RESIDENTE / INQUILINO (1 usuario puede tener N pagos)
            // Ajusta la FK según tu modelo pago (ej. p.idInquilino o p.idUsuario):
            modelBuilder.Entity<pago>()
                .HasOne<usuario>()
                .WithMany()
                .HasForeignKey(p => p.idInquilino)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}