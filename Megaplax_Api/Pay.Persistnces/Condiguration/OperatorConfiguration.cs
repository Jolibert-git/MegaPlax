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
    public class OperatorConfiguration
    : IEntityTypeConfiguration<Operator>
    {
        public void Configure(
            EntityTypeBuilder<Operator> builder)
        {
            builder.ToTable("operators");

            builder.HasKey(o => o.Id);

            builder.Property(o => o.Id)
                .HasColumnName("operator_id")
                .UseIdentityColumn();

            builder.Property(o => o.EmployeeCode)
                .HasColumnName("employee_code")
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsRequired();

            builder.HasIndex(o => o.EmployeeCode)
                .IsUnique();

            builder.Property(o => o.FirstName)
                .HasColumnName("first_name")
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(o => o.LastName)
                .HasColumnName("last_name")
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(o => o.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);

            builder.Property(o => o.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()");

            // Relación 1:N
            builder.HasMany(o => o.Productions)
                .WithOne(p => p.Operator)
                .HasForeignKey(p => p.OperatorId)
                .IsRequired();
        }
    }
}
