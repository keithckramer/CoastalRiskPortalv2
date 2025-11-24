namespace CoastalRiskPortalv2.Domain
{
    public class Building
    {
        // Identity
        public int BuildingId { get; set; }

        // Identification & Location
        public string BuildingName { get; set; } = string.Empty;
        public string StreetAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = "FL";
        public string ZipCode { get; set; } = string.Empty;
        public string County { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        // Physical Characteristics
        public int YearBuilt { get; set; }
        public int NumberOfUnits { get; set; }
        public int NumberOfStories { get; set; }
        public decimal? TotalSquareFootage { get; set; }
        public ConstructionType ConstructionType { get; set; }
        public RoofType RoofType { get; set; }
        public RoofCoveringMaterial RoofCoveringMaterial { get; set; }
        public string RoofGeometry { get; set; } = string.Empty;
        public FoundationType FoundationType { get; set; }

        // Risk & Protection Features
        public decimal? DistanceToCoast { get; set; }
        public string FloodZone { get; set; } = string.Empty;
        public string WindMitigationFeatures { get; set; } = string.Empty;
        public bool HasSprinklerSystem { get; set; }
        public bool HasFireAlarm { get; set; }
        public bool HasSecuritySystem { get; set; }
        public decimal? ElevationAboveSeaLevel { get; set; }

        // Occupancy & Use
        public OccupancyType OccupancyType { get; set; }
        public decimal CommercialUsePercentage { get; set; }

        // Valuation
        public decimal? ReplacementCostEstimate { get; set; }
        public DateTime? LastAppraisalDate { get; set; }
        public decimal? LastAppraisalValue { get; set; }

        // Lifecycle & Status
        public BuildingStatus Status { get; set; }
        public InspectionStatus InspectionStatus { get; set; }
        public decimal? DataQualityScore { get; set; }

        // Metadata
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string LastModifiedBy { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        // Navigation Properties
        // Note: Using ICollection for EF Core compatibility
        public ICollection<Policy> Policies { get; set; } = new List<Policy>();
        // public ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();
    }

    // Enums
    public enum ConstructionType
    {
        Frame = 1,
        Masonry = 2,
        Concrete = 3,
        MasonryVeneer = 4,
        Steel = 5,
        Other = 99
    }

    public enum RoofType
    {
        Hip = 1,
        Gable = 2,
        Flat = 3,
        Gambrel = 4,
        Mansard = 5,
        Other = 99
    }

    public enum RoofCoveringMaterial
    {
        Shingle = 1,
        Tile = 2,
        Metal = 3,
        BuiltUp = 4,
        SinglePly = 5,
        Slate = 6,
        Other = 99
    }

    public enum FoundationType
    {
        Slab = 1,
        ElevatedPilings = 2,
        Basement = 3,
        CrawlSpace = 4,
        Other = 99
    }

    public enum OccupancyType
    {
        OwnerOccupied = 1,
        Rental = 2,
        Mixed = 3,
        Seasonal = 4
    }

    public enum BuildingStatus
    {
        Draft = 1,
        Active = 2,
        UnderReview = 3,
        Inactive = 4
    }

    public enum InspectionStatus
    {
        NotRequired = 1,
        Scheduled = 2,
        Completed = 3,
        Overdue = 4
    }
}