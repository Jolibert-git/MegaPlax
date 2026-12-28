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
    public class WeightBaleConfiguration: IEntityTypeConfiguration<WeightBale>
    {
        public void Configure(EntityTypeBuilder<WeightBale> builder)
        {
            builder.ToTable("weight_bales", t =>
                t.HasCheckConstraint(
                    "CK_weight_bales_hours",
                    "[start_hour] >= 1 AND [end_hour] >= [start_hour] AND [end_hour] <= 12"));

            builder.HasKey(w => w.Id);

            builder.Property(w => w.Id)
                .HasColumnName("weight_bale_id")
                .UseIdentityColumn();

            builder.Property(w => w.CuttingMachineId).HasColumnName("cutting_machine_id");
            builder.Property(w => w.EmployeeId).HasColumnName("employee_id");

            builder.Property(w => w.WeightDate)
                .HasColumnName("weight_date")
                .IsRequired();

            builder.Property(w => w.Shift)
                .HasColumnName("shift")
                .HasConversion<string>()
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(w => w.ProductDescription)
                .HasColumnName("product_description")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(w => w.StandardWeight)
                .HasColumnName("standard_weight")
                .HasPrecision(9, 3);

            builder.Property(w => w.StartHour).HasColumnName("start_hour");
            builder.Property(w => w.EndHour).HasColumnName("end_hour");

            builder.Property(w => w.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasIndex(w => new { w.CuttingMachineId, w.WeightDate, w.Shift });

            builder.HasOne(w => w.CuttingMachine)
                .WithMany()
                .HasForeignKey(w => w.CuttingMachineId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(w => w.Employee)
                .WithMany()
                .HasForeignKey(w => w.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(w => w.Hours)
                .WithOne(h => h.WeightBale)
                .HasForeignKey(h => h.WeightBaleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

