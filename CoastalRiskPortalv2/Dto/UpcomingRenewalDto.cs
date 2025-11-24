namespace CoastalRiskPortalv2.Dto
{
    public class UpcomingRenewalDto
    {
        public string PolicyNumber { get; set; } = string.Empty;

        // Building info
        public string BuildingName { get; set; } = string.Empty;
        public string StreetAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;

        // Policy info
        public DateTime EffectiveDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public int DaysToExpiration { get; set; }
        public decimal AnnualPremium { get; set; }

        // Simple risk indicator
        public int OpenClaimCount { get; set; }
    }
}
