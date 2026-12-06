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
    public class EfficiencyConfiguration
    : IEntityTypeConfiguration<Efficiency>
    {
        public void Configure(
            EntityTypeBuilder<Efficiency> builder)
        {
            builder.ToTable("efficiencys");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("efficiency_id")
                .UseIdentityColumn();

            builder.Property(e => e.ProductionId)
                .HasColumnName("production_id")
                .IsRequired();

            builder.HasIndex(e => e.ProductionId)
                .IsUnique();

            builder.Property(e => e.CalculatedAt)
                .HasColumnName("calculated_at")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()");

            builder.HasOne(e => e.Production)
                .WithOne(p => p.Efficiency)
                .HasForeignKey<Efficiency>(e => e.ProductionId)
                .IsRequired();
        }
    }
}
