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
    public class MachineProductStandardConfiguration
    : IEntityTypeConfiguration<MachineProductStandard>
    {
        public void Configure(
            EntityTypeBuilder<MachineProductStandard> builder)
        {
            builder.ToTable("machine_product_standards");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .HasColumnName("machine_product_standard_id")
                .UseIdentityColumn();

            builder.Property(s => s.CuttingMachineId)
                .HasColumnName("cutting_machine_id")
                .IsRequired();

            builder.Property(s => s.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            builder.Property(s => s.StandardPoundsPerHour)
                .HasColumnName("standard_pounds_per_hour")
                .HasPrecision(10, 2)
                .IsRequired();

            builder.Property(s => s.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()");

            // Una cortadora puede tener varios estándares.
            builder.HasOne(s => s.CuttingMachine)
                .WithMany(c => c.ProductStandards)
                .HasForeignKey(s => s.CuttingMachineId)
                .IsRequired();

            // Un producto puede tener estándares para varias cortadoras.
            builder.HasOne(s => s.Product)
                .WithMany(p => p.MachineStandards)
                .HasForeignKey(s => s.ProductId)
                .IsRequired();

            // Evita duplicar la combinación cortadora-producto.
            builder.HasIndex(s => new
            {
                s.CuttingMachineId,
                s.ProductId
            })
                .IsUnique();
        }
    }
}
