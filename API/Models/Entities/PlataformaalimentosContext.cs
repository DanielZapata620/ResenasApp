using Microsoft.EntityFrameworkCore;

namespace API.Models.Entities
{
    public class PlataformaalimentosContext : DbContext
    {
        public PlataformaalimentosContext(DbContextOptions<PlataformaalimentosContext> options) : base(options)
        {
        }

        public virtual DbSet<Usuario> Usuarios { get; set; }
        public virtual DbSet<Resena> Resenas { get; set; }
        public virtual DbSet<Reaccionresena> Reaccionresenas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.NombreUsuario).IsUnique();
                entity.Property(e => e.Nombre).HasMaxLength(100);
                entity.Property(e => e.Apellido).HasMaxLength(100);
                entity.Property(e => e.NombreUsuario).HasMaxLength(50);
                entity.Property(e => e.Contrasena).HasMaxLength(100);
            });

            modelBuilder.Entity<Resena>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NombrePlatillo).HasMaxLength(100);
                entity.Property(e => e.UbicacionEstablecimiento).HasMaxLength(200);
                entity.Property(e => e.Telefono).HasMaxLength(20);
                entity.HasOne(e => e.Usuario)
                    .WithMany(e => e.Resenas)
                    .HasForeignKey(e => e.UsuarioId);
            });

            modelBuilder.Entity<Reaccionresena>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UsuarioId, e.ResenaId }).IsUnique();
                entity.HasOne(e => e.Usuario)
                    .WithMany(e => e.Reaccionresenas)
                    .HasForeignKey(e => e.UsuarioId);
                entity.HasOne(e => e.Resena)
                    .WithMany(e => e.Reaccionresenas)
                    .HasForeignKey(e => e.ResenaId);
            });
        }
    }
}
