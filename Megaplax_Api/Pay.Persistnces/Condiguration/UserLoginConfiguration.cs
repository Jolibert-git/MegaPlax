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
    public class UserLoginConfiguration : IEntityTypeConfiguration<IdentityUserLogin<int>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserLogin<int>> b)
        {
            b.ToTable("user_logins");
            b.Property(x => x.LoginProvider).HasColumnName("login_provider");
            b.Property(x => x.ProviderKey).HasColumnName("provider_key");
            b.Property(x => x.ProviderDisplayName).HasColumnName("provider_display_name");
            b.Property(x => x.UserId).HasColumnName("user_id");
        }
    }
}
