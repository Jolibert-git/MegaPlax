using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Persistnces.Context
{
    public class ApplicationDbContext: IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Operator> Operators => Set<Operator>();

        public DbSet<CuttingMachine> CuttingMachines
            => Set<CuttingMachine>();

        public DbSet<Product> Products => Set<Product>();

        public DbSet<MachineProductStandard> MachineProductStandards
            => Set<MachineProductStandard>();

        public DbSet<Production> Productions => Set<Production>();

        public DbSet<Efficiency> Efficiencies => Set<Efficiency>();

        protected override void OnModelCreating( ModelBuilder modelBuilder)
        {
            // Aplicar primero las configuraciones de ASP.NET Identity.


            base.OnModelCreating(modelBuilder);

            // Aplicar las configuraciones de nuestras entidades.


            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly);
        }
    }
}

