using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Persistnces.Condiguration
{
    public class ProductConfiguration
    : IEntityTypeConfiguration<Product>
    {
        public void Configure(
            EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("products");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("product_id")
                .UseIdentityColumn();

            builder.Property(p => p.ProductCode)
                .HasColumnName("product_code")
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsRequired();

            builder.HasIndex(p => p.ProductCode)
                .IsUnique();

            builder.Property(p => p.ProductName)
                .HasColumnName("product_name")
                .HasMaxLength(150)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(p => p.Description)
                .HasColumnName("description_products")
                .HasMaxLength(500)
                .IsUnicode(false);


            builder.Property(p => p.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);

            builder.Property(p => p.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()");

            // Relaciones
            builder.HasMany(p => p.MachineStandards)
                .WithOne(s => s.Product)
                .HasForeignKey(s => s.ProductId);

            builder.HasMany(p => p.Productions)
                .WithOne(p => p.Product)
                .HasForeignKey(p => p.ProductId);
        }
    }
}
