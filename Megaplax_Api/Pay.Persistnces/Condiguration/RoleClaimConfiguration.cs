using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Persistnces.Condiguration
{
    public class RoleClaimConfiguration : IEntityTypeConfiguration<IdentityRoleClaim<int>>
    {
        public void Configure(EntityTypeBuilder<IdentityRoleClaim<int>> b)
        {
            b.ToTable("role_claims");
            b.Property(x => x.Id).HasColumnName("role_claim_id");
            b.Property(x => x.RoleId).HasColumnName("role_id");
            b.Property(x => x.ClaimType).HasColumnName("claim_type");
            b.Property(x => x.ClaimValue).HasColumnName("claim_value");
        }
    }
}
