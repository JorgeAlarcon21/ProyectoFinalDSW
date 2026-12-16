
using AgroStock.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgroStock.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Ubicacion> Ubicaciones { get; set; }
        public DbSet<Lote> Lotes { get; set; }

        // NUEVAS ENTIDADES DE SALIDAS
        public DbSet<Salida> Salidas { get; set; }
        public DbSet<SalidaDetalle> SalidaDetalles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==========================================
            // PRODUCTO
            // ==========================================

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

            // ==========================================
            // UBICACION
            // ==========================================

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

            // ==========================================
            // LOTE
            // ==========================================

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

                entity.HasOne(l => l.Producto)
                    .WithMany(p => p.Lotes)
                    .HasForeignKey(l => l.IdProducto)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Lote_Producto");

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

            // ==========================================
            // SALIDA - CABECERA
            // ==========================================

            modelBuilder.Entity<Salida>(entity =>
            {
                entity.ToTable("Salida", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Salida_TotalCantidad",
                        "[TotalCantidad] > 0");
                });

                entity.HasKey(s => s.IdSalida)
                    .HasName("PK_Salida");

                entity.Property(s => s.FechaSalida)
                    .IsRequired()
                    .HasColumnType("datetime2");

                entity.Property(s => s.IdUsuario)
                    .IsRequired()
                    .HasMaxLength(450);

                entity.Property(s => s.Observaciones)
                    .HasMaxLength(250);

                entity.Property(s => s.TotalCantidad)
                    .HasPrecision(18, 2);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(s => s.IdUsuario)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Salida_Usuario");

                entity.HasIndex(s => s.FechaSalida)
                    .HasDatabaseName("IX_Salida_FechaSalida");

                entity.HasIndex(s => s.IdUsuario)
                    .HasDatabaseName("IX_Salida_IdUsuario");
            });

            // ==========================================
            // SALIDA DETALLE
            // ==========================================

            modelBuilder.Entity<SalidaDetalle>(entity =>
            {
                entity.ToTable("SalidaDetalle", table =>
                {
                    table.HasCheckConstraint(
                        "CK_SalidaDetalle_Cantidad",
                        "[Cantidad] > 0");

                    table.HasCheckConstraint(
                        "CK_SalidaDetalle_StockAnterior",
                        "[StockAnterior] >= 0");

                    table.HasCheckConstraint(
                        "CK_SalidaDetalle_StockPosterior",
                        "[StockPosterior] >= 0");

                    table.HasCheckConstraint(
                        "CK_SalidaDetalle_StockConsistente",
                        "[StockPosterior] = [StockAnterior] - [Cantidad]");
                });

                entity.HasKey(d => d.IdSalidaDetalle)
                    .HasName("PK_SalidaDetalle");

                entity.Property(d => d.Cantidad)
                    .HasPrecision(12, 2);

                entity.Property(d => d.StockAnterior)
                    .HasPrecision(12, 2);

                entity.Property(d => d.StockPosterior)
                    .HasPrecision(12, 2);

                entity.HasOne(d => d.Salida)
                    .WithMany(s => s.Detalles)
                    .HasForeignKey(d => d.IdSalida)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalidaDetalle_Salida");

                entity.HasOne(d => d.Lote)
                    .WithMany()
                    .HasForeignKey(d => d.IdLote)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalidaDetalle_Lote");

                entity.HasIndex(d => new
                {
                    d.IdSalida,
                    d.IdLote
                })
                    .IsUnique()
                    .HasDatabaseName("UQ_SalidaDetalle_Salida_Lote");

                entity.HasIndex(d => d.IdLote)
                    .HasDatabaseName("IX_SalidaDetalle_IdLote");
            });
        }
    }
}
