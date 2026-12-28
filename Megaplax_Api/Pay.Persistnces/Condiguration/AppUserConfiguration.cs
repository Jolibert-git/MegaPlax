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
    public class AppUserConfiguration
        : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> b)
        {
            b.ToTable("users");

            b.Property(u => u.Id).HasColumnName("user_id");
            b.Property(u => u.UserName).HasColumnName("user_name");
            b.Property(u => u.NormalizedUserName).HasColumnName("normalized_user_name");
            b.Property(u => u.Email).HasColumnName("email");
            b.Property(u => u.NormalizedEmail).HasColumnName("normalized_email");
            b.Property(u => u.EmailConfirmed).HasColumnName("email_confirmed");
            b.Property(u => u.PasswordHash).HasColumnName("password_hash");
            b.Property(u => u.SecurityStamp).HasColumnName("security_stamp");
            b.Property(u => u.ConcurrencyStamp).HasColumnName("concurrency_stamp");
            b.Property(u => u.PhoneNumber).HasColumnName("phone_number");
            b.Property(u => u.PhoneNumberConfirmed).HasColumnName("phone_number_confirmed");
            b.Property(u => u.TwoFactorEnabled).HasColumnName("two_factor_enabled");
            b.Property(u => u.LockoutEnd).HasColumnName("lockout_end");
            b.Property(u => u.LockoutEnabled).HasColumnName("lockout_enabled");
            b.Property(u => u.AccessFailedCount).HasColumnName("access_failed_count");

            b.Property(u => u.EmployeeId).HasColumnName("employee_id").IsRequired();
            b.Property(u => u.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            b.Property(u => u.CreatedAt).HasColumnName("created_at")
                .HasColumnType("datetime2").HasDefaultValueSql("SYSDATETIME()");

            b.HasOne(u => u.Employee)
                .WithOne(e => e.User)
                .HasForeignKey<AppUser>(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);



            b.Property(u => u.EmployeeId)
                .HasColumnName("employee_id")
                .IsRequired();

            b.Property(u => u.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);

            b.Property(u => u.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()");

            // Relación 1:1 con Employee
            b.HasOne(u => u.Employee)
                .WithOne(e => e.User)
                .HasForeignKey<AppUser>(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

