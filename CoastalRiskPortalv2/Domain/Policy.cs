namespace CoastalRiskPortalv2.Domain
{
    public class Policy
    {
        // Identity
        public int PolicyId { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;
        public string QuoteNumber { get; set; } = string.Empty;
        public int? PriorPolicyId { get; set; }
        public string PriorPolicyNumber { get; set; } = string.Empty;

        // Foreign Key to Building
        public int BuildingId { get; set; }

        // Policyholder Information
        public string PolicyholderName { get; set; } = string.Empty;
        public PolicyholderType PolicyholderType { get; set; }
        public string PolicyholderEmail { get; set; } = string.Empty;
        public string PolicyholderPhone { get; set; } = string.Empty;
        public string MailingAddress { get; set; } = string.Empty;
        public string MailingCity { get; set; } = string.Empty;
        public string MailingState { get; set; } = string.Empty;
        public string MailingZipCode { get; set; } = string.Empty;

        // Policy Term & Timing
        public DateTime EffectiveDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime? BindDate { get; set; }
        public DateTime? QuoteDate { get; set; }
        public DateTime? CancellationDate { get; set; }
        public int PolicyTermMonths { get; set; }

        // Coverage & Limits
        public CoverageType CoverageType { get; set; }
        public decimal DwellingLimit { get; set; }
        public decimal? OtherStructuresLimit { get; set; }
        public decimal? PersonalPropertyLimit { get; set; }
        public decimal? LossOfUseLimit { get; set; }
        public decimal? LiabilityLimit { get; set; }
        public decimal? MedicalPaymentsLimit { get; set; }

        // Deductibles
        public decimal AllOtherPerilsDeductible { get; set; }
        public DeductibleType AllOtherPerilsDeductibleType { get; set; }
        public decimal HurricaneDeductible { get; set; }
        public DeductibleType HurricaneDeductibleType { get; set; }
        public decimal? FloodDeductible { get; set; }

        // Premium & Financials
        public decimal AnnualPremium { get; set; }
        public decimal? BasePremium { get; set; }
        public decimal? WindMitigationDiscount { get; set; }
        public decimal? PolicyFee { get; set; }
        public decimal? SurplusLinesTax { get; set; }
        public decimal? StampingFee { get; set; }
        public decimal TotalPremiumDue { get; set; }
        public PaymentPlan PaymentPlan { get; set; }
        public decimal? DownPayment { get; set; }

        // Underwriting & Rating
        public int? UnderwriterId { get; set; }
        public string UnderwriterName { get; set; } = string.Empty;
        public int? AgentId { get; set; }
        public string AgentName { get; set; } = string.Empty;
        public decimal? AgentCommissionPercent { get; set; }
        public decimal? RiskScore { get; set; }
        public string TerritoryCode { get; set; } = string.Empty;
        public string RateVersion { get; set; } = string.Empty;

        // Status & Workflow
        public PolicyStatus PolicyStatus { get; set; }
        public string CancellationReason { get; set; } = string.Empty;
        public string NonRenewalReason { get; set; } = string.Empty;

        // Compliance & Documentation
        public string PolicyDocumentUrl { get; set; } = string.Empty;
        public string DeclarationsPageUrl { get; set; } = string.Empty;
        public string IssuedByState { get; set; } = "FL";
        public string FormEdition { get; set; } = string.Empty;
        public int EndorsementCount { get; set; }

        // Metadata
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string LastModifiedBy { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        // Navigation Properties
        // Note: Uncomment when Building and other entities are available
        public Building Building { get; set; } = null!;
        // public Policy? PriorPolicy { get; set; }
        // public Policy? RenewalPolicy { get; set; }
        public ICollection<Claim> Claims { get; set; } = new List<Claim>();
        // public ICollection<PolicyEndorsement> Endorsements { get; set; } = new List<PolicyEndorsement>();
        // public ICollection<Document> Documents { get; set; } = new List<Document>();
        // public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }

    // Enums
    public enum PolicyholderType
    {
        Individual = 1,
        Corporation = 2,
        LLC = 3,
        HOA = 4,
        Trust = 5,
        Partnership = 6,
        Other = 99
    }

    public enum CoverageType
    {
        NamedPeril = 1,
        AllRisk = 2,
        WindOnly = 3,
        FloodOnly = 4,
        WindAndHail = 5,
        Other = 99
    }

    public enum DeductibleType
    {
        Flat = 1,
        PercentageOfDwelling = 2
    }

    public enum PaymentPlan
    {
        PaidInFull = 1,
        Installment_Monthly = 2,
        Installment_Quarterly = 3,
        Installment_SemiAnnual = 4
    }

    public enum PolicyStatus
    {
        Quote = 1,
        Pending = 2,
        Bound = 3,
        Active = 4,
        Expired = 5,
        Cancelled = 6,
        NonRenewed = 7
    }
}
