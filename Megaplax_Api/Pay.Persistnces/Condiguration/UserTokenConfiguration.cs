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
    public class UserTokenConfiguration : IEntityTypeConfiguration<IdentityUserToken<int>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserToken<int>> b)
        {
            b.ToTable("user_tokens");
            b.Property(x => x.UserId).HasColumnName("user_id");
            b.Property(x => x.LoginProvider).HasColumnName("login_provider");
            b.Property(x => x.Name).HasColumnName("name");
            b.Property(x => x.Value).HasColumnName("value");
        }
    }
}
