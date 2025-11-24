namespace CoastalRiskPortalv2.Domain
{
    public class Claim
    {
        // Identity
        public int ClaimId { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;

        // Foreign Keys
        public int PolicyId { get; set; }
        public int BuildingId { get; set; }

        // Loss Event Information
        public DateTime LossDate { get; set; }
        public DateTime ReportedDate { get; set; }
        public LossType LossType { get; set; }
        public int? CatastropheEventId { get; set; }
        public string CatastropheEventName { get; set; } = string.Empty;
        public string LossDescription { get; set; } = string.Empty;
        public string LossCause { get; set; } = string.Empty;

        // Loss Location & Scope
        public string DamageLocation { get; set; } = string.Empty;
        public bool IsPartialLoss { get; set; }
        public bool IsCatastropheLoss { get; set; }
        public int? NumberOfUnitsAffected { get; set; }

        // Financial Information
        public decimal? EstimatedLossAmount { get; set; }
        public decimal ReserveAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DeductibleAmount { get; set; }
        public decimal? NetPaymentAmount { get; set; }
        public decimal? RecoveryAmount { get; set; }
        public decimal? OutstandingReserve { get; set; }

        // Coverage Information
        public CoveragePart CoveragePart { get; set; }
        public decimal CoverageLimit { get; set; }
        public decimal AppliedDeductible { get; set; }

        // Adjuster & Assignment
        public int? AdjusterId { get; set; }
        public string AdjusterName { get; set; } = string.Empty;
        public DateTime? AssignedDate { get; set; }
        public DateTime? InspectionDate { get; set; }
        public string AdjusterNotes { get; set; } = string.Empty;

        // Status & Workflow
        public ClaimStatus ClaimStatus { get; set; }
        public string DenialReason { get; set; } = string.Empty;
        public DateTime? ClosedDate { get; set; }
        public string ClosedBy { get; set; } = string.Empty;

        // Litigation & Special Handling
        public bool IsLitigated { get; set; }
        public DateTime? LitigationDate { get; set; }
        public string AttorneyName { get; set; } = string.Empty;
        public bool IsFraudSuspected { get; set; }
        public string FraudInvestigationNotes { get; set; } = string.Empty;

        // Payments Summary
        public int NumberOfPayments { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public decimal? LastPaymentAmount { get; set; }

        // Document References
        public string ClaimDocumentsFolderId { get; set; } = string.Empty;
        public string EstimateDocumentUrl { get; set; } = string.Empty;
        public string ProofOfLossDocumentUrl { get; set; } = string.Empty;

        // Compliance & Reporting
        public bool ReportedToReinsurer { get; set; }
        public DateTime? ReinsurerNotificationDate { get; set; }
        public string ISOClaimNumber { get; set; } = string.Empty;

        // Metadata
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string LastModifiedBy { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        // Navigation Properties
        // Note: Uncomment when Policy, Building, and other entities are available
        public Policy Policy { get; set; } = null!;
        // public Building Building { get; set; } = null!;
        // public CatastropheEvent? CatastropheEvent { get; set; }
        // public ICollection<ClaimPayment> Payments { get; set; } = new List<ClaimPayment>();
        // public ICollection<ClaimDocument> Documents { get; set; } = new List<ClaimDocument>();
        // public ICollection<ClaimNote> Notes { get; set; } = new List<ClaimNote>();
    }

    // Enums
    public enum LossType
    {
        Hurricane = 1,
        Tornado = 2,
        Wind = 3,
        Hail = 4,
        Fire = 5,
        Lightning = 6,
        Water = 7,
        Flood = 8,
        Theft = 9,
        Vandalism = 10,
        Explosion = 11,
        Collapse = 12,
        Other = 99
    }

    public enum ClaimStatus
    {
        Reported = 1,
        UnderReview = 2,
        InspectionScheduled = 3,
        InspectionCompleted = 4,
        Approved = 5,
        PartiallyPaid = 6,
        Closed = 7,
        Denied = 8,
        Withdrawn = 9,
        Reopened = 10
    }

    public enum CoveragePart
    {
        Dwelling = 1,
        OtherStructures = 2,
        PersonalProperty = 3,
        LossOfUse = 4,
        Liability = 5,
        MedicalPayments = 6
    }
}
