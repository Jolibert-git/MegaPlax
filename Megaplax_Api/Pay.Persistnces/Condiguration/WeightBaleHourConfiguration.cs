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
    public class WeightBaleHourConfiguration : IEntityTypeConfiguration<WeightBaleHour>
    {
        public void Configure(EntityTypeBuilder<WeightBaleHour> builder)
        {
            builder.ToTable("weight_bale_hours", t =>
                t.HasCheckConstraint("CK_weight_bale_hours_hour", "[hour_number] BETWEEN 1 AND 12"));

            builder.HasKey(h => h.Id);

            builder.Property(h => h.Id)
                .HasColumnName("weight_bale_hour_id")
                .UseIdentityColumn();

            builder.Property(h => h.WeightBaleId).HasColumnName("weight_bale_id");
            builder.Property(h => h.HourNumber).HasColumnName("hour_number");

            builder.Property(h => h.Weight)
                .HasColumnName("weight")
                .HasPrecision(9, 3);

            builder.Property(h => h.BaleNumber).HasColumnName("bale_number");

            // Una sola medición por hora dentro de cada tramo
            builder.HasIndex(h => new { h.WeightBaleId, h.HourNumber }).IsUnique();
        }
    }
}

