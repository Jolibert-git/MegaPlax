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
    public class ProductionConfiguration
    : IEntityTypeConfiguration<Production>
    {
        public void Configure(
            EntityTypeBuilder<Production> builder)
        {
            builder.ToTable("productions");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("production_id")
                .UseIdentityColumn();

            builder.Property(p => p.OperatorId)
                .HasColumnName("operator_id")
                .IsRequired();

            builder.Property(p => p.CuttingMachineId)
                .HasColumnName("cutting_machine_id")
                .IsRequired();

            builder.Property(p => p.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            builder.Property(p => p.ProductionDate)
                .HasColumnName("production_date")
                .HasColumnType("date")
                .IsRequired();

            builder.Property(p => p.ShiftCode)
                .HasColumnName("shift_code")
                .HasMaxLength(10)
                .IsUnicode(false);

            builder.Property(p => p.PlannedBales)
                .HasColumnName("planned_bales")
                .HasDefaultValue(0)
                .IsRequired();

            builder.Property(p => p.ActualBales)
                .HasColumnName("actual_bales")
                .HasDefaultValue(0)
                .IsRequired();

            builder.Property(p => p.StartTime)
                .HasColumnName("start_time")
                .HasColumnType("datetime2");

            builder.Property(p => p.EndTime)
                .HasColumnName("end_time")
                .HasColumnType("datetime2");

            builder.Property(p => p.Notes)
                .HasColumnName("notes")
                .HasMaxLength(500)
                .IsUnicode(false);

            builder.Property(p => p.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()");

            // Relaciones N:1
            builder.HasOne(p => p.Operator)
                .WithMany(o => o.Productions)
                .HasForeignKey(p => p.OperatorId)
                .IsRequired();

            builder.HasOne(p => p.CuttingMachine)
                .WithMany(c => c.Productions)
                .HasForeignKey(p => p.CuttingMachineId)
                .IsRequired();

            builder.HasOne(p => p.Product)
                .WithMany(pr => pr.Productions)
                .HasForeignKey(p => p.ProductId)
                .IsRequired();

            // Relación 1:1 con Efficiency
            builder.HasOne(p => p.Efficiency)
                .WithOne(e => e.Production)
                .HasForeignKey<Efficiency>(e => e.ProductionId);
        }
    }
}
