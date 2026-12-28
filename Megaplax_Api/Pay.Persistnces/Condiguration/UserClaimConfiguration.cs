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
    public class UserClaimConfiguration : IEntityTypeConfiguration<IdentityUserClaim<int>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserClaim<int>> b)
        {
            b.ToTable("user_claims");
            b.Property(x => x.Id).HasColumnName("user_claim_id");
            b.Property(x => x.UserId).HasColumnName("user_id");
            b.Property(x => x.ClaimType).HasColumnName("claim_type");
            b.Property(x => x.ClaimValue).HasColumnName("claim_value");
        }
    }
}
