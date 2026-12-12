
using AgroStock.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgroStock.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tablas principales del inventario
        public DbSet<Producto> Productos { get; set; }

        public DbSet<Ubicacion> Ubicaciones { get; set; }

        public DbSet<Lote> Lotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================================
            // CONFIGURACION DE PRODUCTO
            // =====================================

            modelBuilder.Entity<Producto>(entity =>
            {
                entity.ToTable("Producto");

                entity.HasKey(p => p.IdProducto)
                    .HasName("PK_Producto");

                entity.Property(p => p.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Descripcion)
                    .HasMaxLength(250);

                entity.HasIndex(p => p.Nombre)
                    .IsUnique()
                    .HasDatabaseName("UQ_Producto_Nombre");
            });

            // =====================================
            // CONFIGURACION DE UBICACION
            // =====================================

            modelBuilder.Entity<Ubicacion>(entity =>
            {
                entity.ToTable("Ubicacion");

                entity.HasKey(u => u.IdUbicacion)
                    .HasName("PK_Ubicacion");

                entity.Property(u => u.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(u => u.Nombre)
                    .IsUnique()
                    .HasDatabaseName("UQ_Ubicacion_Nombre");
            });

            // =====================================
            // CONFIGURACION DE LOTE
            // =====================================

            modelBuilder.Entity<Lote>(entity =>
            {
                entity.ToTable("Lote", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Lote_Calidad",
                        "[Calidad] IN (N'Codex', N'Europa')");

                    table.HasCheckConstraint(
                        "CK_Lote_Estado",
                        "[Estado] IN ('MP', 'PT')");

                    table.HasCheckConstraint(
                        "CK_Lote_Stock",
                        "[Stock] >= 0");
                });

                entity.HasKey(l => l.IdLote)
                    .HasName("PK_Lote");

                entity.Property(l => l.CodigoLote)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(l => l.CodigoLote)
                    .IsUnique()
                    .HasDatabaseName("UQ_Lote_CodigoLote");

                entity.Property(l => l.FechaIngreso)
                    .HasColumnType("date")
                    .IsRequired();

                entity.Property(l => l.UltimaFumigacion)
                    .HasColumnType("date");

                entity.Property(l => l.Calidad)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(l => l.Estado)
                    .IsRequired()
                    .HasColumnType("char(2)");

                entity.Property(l => l.Stock)
                    .HasPrecision(12, 2)
                    .HasDefaultValue(0m);

                entity.Property(l => l.Comentarios)
                    .HasMaxLength(250);

                // Relacion Lote - Producto
                entity.HasOne(l => l.Producto)
                    .WithMany(p => p.Lotes)
                    .HasForeignKey(l => l.IdProducto)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Lote_Producto");

                // Relacion Lote - Ubicacion
                entity.HasOne(l => l.Ubicacion)
                    .WithMany(u => u.Lotes)
                    .HasForeignKey(l => l.IdUbicacion)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Lote_Ubicacion");

                entity.HasIndex(l => l.IdProducto)
                    .HasDatabaseName("IX_Lote_IdProducto");

                entity.HasIndex(l => l.IdUbicacion)
                    .HasDatabaseName("IX_Lote_IdUbicacion");
            });
        }
    }
}
