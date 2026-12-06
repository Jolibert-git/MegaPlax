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
    public class CuttingMachineConfiguration
    : IEntityTypeConfiguration<CuttingMachine>
    {
        public void Configure(
            EntityTypeBuilder<CuttingMachine> builder)
        {
            builder.ToTable("cutting_machines");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .HasColumnName("cutting_machine_id")
                .UseIdentityColumn();

            builder.Property(c => c.MachineCode)
                .HasColumnName("machine_code")
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsRequired();

            builder.HasIndex(c => c.MachineCode)
                .IsUnique();

            builder.Property(c => c.MachineName)
                .HasColumnName("machine_name")
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(c => c.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);

            // Relaciones
            builder.HasMany(c => c.ProductStandards)
                .WithOne(s => s.CuttingMachine)
                .HasForeignKey(s => s.CuttingMachineId);

            builder.HasMany(c => c.Productions)
                .WithOne(p => p.CuttingMachine)
                .HasForeignKey(p => p.CuttingMachineId);
        }
    }
}
