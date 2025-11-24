using CoastalRiskPortalv2.Domain;
using CoastalRiskPortalv2.Dto;
using CoastalRiskPortalv2.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoastalRiskPortalv2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RenewalsController : ControllerBase
    {
        private readonly CoastalRiskDbContext _db;

        public RenewalsController(CoastalRiskDbContext db)
        {
            _db = db;
        }

        // GET /api/renewals?days=60
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UpcomingRenewalDto>>> GetUpcomingRenewals(int days = 60)
        {
            var today = DateTime.Today;
            var cutoff = today.AddDays(days);
            var renewalsQuery = _db.Policies
                .Include(p => p.Building)
                .Include(p => p.Claims)
                .Where(p => p.AnnualPremium > 20000);

            // Core query: active policies expiring within X days
            //var renewalsQuery = _db.Policies
            //    .Include(p => p.Building)
            //    .Include(p => p.Claims) // if you have navigation property; else adjust
            //    .Where(p =>
            //        p.PolicyStatus == PolicyStatus.Pending &&
            //        p.ExpirationDate >= today &&
            //        p.ExpirationDate <= cutoff);

            var renewals = await renewalsQuery
                .Select(p => new UpcomingRenewalDto
                {
                    PolicyNumber = p.PolicyNumber,
                    BuildingName = p.Building.BuildingName,
                    StreetAddress = p.Building.StreetAddress,
                    City = p.Building.City,
                    State = p.Building.State,
                    ZipCode = p.Building.ZipCode,
                    EffectiveDate = p.EffectiveDate,
                    ExpirationDate = p.ExpirationDate,
                    // If you're on SQL Server, this uses DATEADD/DATEDIFF; otherwise just (p.ExpirationDate - today).Days
                    DaysToExpiration = EF.Functions.DateDiffDay(today, p.ExpirationDate),
                    AnnualPremium = p.AnnualPremium,
                    OpenClaimCount = p.Claims.Count(c => c.ClaimStatus == ClaimStatus.UnderReview)
                })
                .OrderBy(r => r.DaysToExpiration)
                .ToListAsync();

            return Ok(renewals);
        }
    }
}
