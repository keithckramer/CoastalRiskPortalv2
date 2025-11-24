using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoastalRiskPortalv2.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Buildings",
                columns: table => new
                {
                    BuildingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StreetAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    County = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    YearBuilt = table.Column<int>(type: "int", nullable: false),
                    NumberOfUnits = table.Column<int>(type: "int", nullable: false),
                    NumberOfStories = table.Column<int>(type: "int", nullable: false),
                    TotalSquareFootage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ConstructionType = table.Column<int>(type: "int", nullable: false),
                    RoofType = table.Column<int>(type: "int", nullable: false),
                    RoofCoveringMaterial = table.Column<int>(type: "int", nullable: false),
                    RoofGeometry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FoundationType = table.Column<int>(type: "int", nullable: false),
                    DistanceToCoast = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FloodZone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WindMitigationFeatures = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HasSprinklerSystem = table.Column<bool>(type: "bit", nullable: false),
                    HasFireAlarm = table.Column<bool>(type: "bit", nullable: false),
                    HasSecuritySystem = table.Column<bool>(type: "bit", nullable: false),
                    ElevationAboveSeaLevel = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OccupancyType = table.Column<int>(type: "int", nullable: false),
                    CommercialUsePercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ReplacementCostEstimate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LastAppraisalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastAppraisalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    InspectionStatus = table.Column<int>(type: "int", nullable: false),
                    DataQualityScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buildings", x => x.BuildingId);
                });

            migrationBuilder.CreateTable(
                name: "Policies",
                columns: table => new
                {
                    PolicyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PolicyNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuoteNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PriorPolicyId = table.Column<int>(type: "int", nullable: true),
                    PriorPolicyNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuildingId = table.Column<int>(type: "int", nullable: false),
                    PolicyholderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PolicyholderType = table.Column<int>(type: "int", nullable: false),
                    PolicyholderEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PolicyholderPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MailingAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MailingCity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MailingState = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MailingZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BindDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QuoteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancellationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PolicyTermMonths = table.Column<int>(type: "int", nullable: false),
                    CoverageType = table.Column<int>(type: "int", nullable: false),
                    DwellingLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OtherStructuresLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PersonalPropertyLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LossOfUseLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LiabilityLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MedicalPaymentsLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AllOtherPerilsDeductible = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AllOtherPerilsDeductibleType = table.Column<int>(type: "int", nullable: false),
                    HurricaneDeductible = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HurricaneDeductibleType = table.Column<int>(type: "int", nullable: false),
                    FloodDeductible = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AnnualPremium = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BasePremium = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WindMitigationDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PolicyFee = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SurplusLinesTax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StampingFee = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalPremiumDue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentPlan = table.Column<int>(type: "int", nullable: false),
                    DownPayment = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UnderwriterId = table.Column<int>(type: "int", nullable: true),
                    UnderwriterName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AgentId = table.Column<int>(type: "int", nullable: true),
                    AgentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AgentCommissionPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RiskScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TerritoryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RateVersion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PolicyStatus = table.Column<int>(type: "int", nullable: false),
                    CancellationReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NonRenewalReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PolicyDocumentUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeclarationsPageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IssuedByState = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FormEdition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndorsementCount = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Policies", x => x.PolicyId);
                    table.ForeignKey(
                        name: "FK_Policies_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "BuildingId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Claims",
                columns: table => new
                {
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PolicyId = table.Column<int>(type: "int", nullable: false),
                    BuildingId = table.Column<int>(type: "int", nullable: false),
                    LossDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReportedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LossType = table.Column<int>(type: "int", nullable: false),
                    CatastropheEventId = table.Column<int>(type: "int", nullable: true),
                    CatastropheEventName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LossDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LossCause = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DamageLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPartialLoss = table.Column<bool>(type: "bit", nullable: false),
                    IsCatastropheLoss = table.Column<bool>(type: "bit", nullable: false),
                    NumberOfUnitsAffected = table.Column<int>(type: "int", nullable: true),
                    EstimatedLossAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReserveAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeductibleAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetPaymentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RecoveryAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OutstandingReserve = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CoveragePart = table.Column<int>(type: "int", nullable: false),
                    CoverageLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AppliedDeductible = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdjusterId = table.Column<int>(type: "int", nullable: true),
                    AdjusterName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdjusterNotes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClaimStatus = table.Column<int>(type: "int", nullable: false),
                    DenialReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsLitigated = table.Column<bool>(type: "bit", nullable: false),
                    LitigationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AttorneyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFraudSuspected = table.Column<bool>(type: "bit", nullable: false),
                    FraudInvestigationNotes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumberOfPayments = table.Column<int>(type: "int", nullable: false),
                    LastPaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastPaymentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ClaimDocumentsFolderId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstimateDocumentUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProofOfLossDocumentUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReportedToReinsurer = table.Column<bool>(type: "bit", nullable: false),
                    ReinsurerNotificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ISOClaimNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Claims", x => x.ClaimId);
                    table.ForeignKey(
                        name: "FK_Claims_Policies_PolicyId",
                        column: x => x.PolicyId,
                        principalTable: "Policies",
                        principalColumn: "PolicyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Claims_PolicyId",
                table: "Claims",
                column: "PolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_Policies_BuildingId",
                table: "Policies",
                column: "BuildingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Claims");

            migrationBuilder.DropTable(
                name: "Policies");

            migrationBuilder.DropTable(
                name: "Buildings");
        }
    }
}
