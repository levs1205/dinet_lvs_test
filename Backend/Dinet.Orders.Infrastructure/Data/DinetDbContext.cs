using Microsoft.EntityFrameworkCore;
using Dinet.Orders.Domain.Entities;

namespace Dinet.Orders.Infrastructure.Data
{
    public class DinetDbContext : DbContext
    {
        public DinetDbContext(DbContextOptions<DinetDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrdersDetails { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Orden
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Customer)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Date)
                    .IsRequired();
                entity.Property(e => e.Total)
                    .HasColumnType("decimal(18,2)");
                entity.Property(e => e.CreatedAt)
                    .IsRequired();
                entity.Property(e => e.UpdatedAt);

                // Índice único para garantizar una orden por cliente por día
                entity.HasIndex(e => new { e.Customer, e.Date })
                    .IsUnique()
                    .HasDatabaseName("IX_Order_Customer_Date");

                // Relación con DetalleOrden
                entity.HasMany(e => e.Details)
                    .WithOne(d => d.Order)
                    .HasForeignKey(d => d.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de DetalleOrden
            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Product)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Quantity)
                    .IsRequired();
                entity.Property(e => e.UnitPrice)
                    .HasColumnType("decimal(18,2)");
                entity.Property(e => e.Subtotal)
                    .HasColumnType("decimal(18,2)");
                entity.Property(e => e.CreatedAt)
                    .IsRequired();
                entity.Property(e => e.UpdatedAt);

                // Relación con Orden
                entity.HasOne(e => e.Order)
                    .WithMany(o => o.Details)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de Usuario
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(255);
                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(20);
                entity.Property(e => e.IsActive)
                    .IsRequired();
                entity.Property(e => e.CreatedAt)
                    .IsRequired();
                entity.Property(e => e.UpdatedAt);
                entity.Property(e => e.LastAccess);

                // Índice único para Username
                entity.HasIndex(e => e.Username)
                    .IsUnique()
                    .HasDatabaseName("IX_User_Username");
            });
        }
    }
}