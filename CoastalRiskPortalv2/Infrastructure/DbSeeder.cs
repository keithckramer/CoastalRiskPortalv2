using CoastalRiskPortalv2.Domain;
using CoastalRiskPortalv2.Persistence;

namespace CoastalRiskPortalv2.Infrastructure
{
    public class DbSeeder
    {
        public static void Seed(CoastalRiskDbContext db)
        {
            if (db.Buildings.Any())
            {
                // Already seeded
                return;
            }

            var building = new Building
            {
                BuildingName = "Sunset Beach Condos",
                StreetAddress = "123 Ocean Blvd",
                City = "St. Petersburg",
                State = "FL",
                ZipCode = "33701",
                YearBuilt = 1995,
                NumberOfStories = 10,
                TotalSquareFootage = 85000,
                DistanceToCoast = 500
            };

            var policy = new Policy
            {
                PolicyNumber = "ACIC-100001",
                Building = building,
                EffectiveDate = DateTime.Today.AddMonths(-6),
                ExpirationDate = DateTime.Today.AddMonths(6),
                AnnualPremium = 25000m,
                PolicyStatus = PolicyStatus.Pending,
            };

            var claim = new Claim
            {
                ClaimNumber = "CLM-0001",
                Policy = policy,
                LossDate = DateTime.Today.AddMonths(-3),
                PaidAmount = 5000m,
                ClaimStatus = ClaimStatus.UnderReview
            };

            db.Buildings.Add(building);
            db.Policies.Add(policy);
            db.Claims.Add(claim);

            db.SaveChanges();
        }
    }
}
