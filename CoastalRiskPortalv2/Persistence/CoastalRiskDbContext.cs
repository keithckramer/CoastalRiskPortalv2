using CoastalRiskPortalv2.Domain;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CoastalRiskPortalv2.Persistence
{
    public class CoastalRiskDbContext : DbContext
    {
        public CoastalRiskDbContext(DbContextOptions<CoastalRiskDbContext> options)
        : base(options)
        {
        }

        public DbSet<Building> Buildings { get; set; } = null!;
        public DbSet<Policy> Policies { get; set; } = null!;
        public DbSet<Claim> Claims { get; set; } = null!;
    }
}
