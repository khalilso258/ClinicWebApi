using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Clinic.Migrations
{
    /// <inheritdoc />
    public partial class PhysiotherapyDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BodyRegions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BodyRegions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MuscleToneScales",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuscleToneScales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientFamilyHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ConditionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsCancer = table.Column<bool>(type: "bit", nullable: false),
                    CancerType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientFamilyHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientFamilyHistories_Patients_ClinicId_PatientId",
                        columns: x => new { x.ClinicId, x.PatientId },
                        principalTable: "Patients",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientMedicalConditions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConditionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DiagnosedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientMedicalConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientMedicalConditions_Patients_ClinicId_PatientId",
                        columns: x => new { x.ClinicId, x.PatientId },
                        principalTable: "Patients",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientMedications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Frequency = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientMedications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientMedications_Patients_ClinicId_PatientId",
                        columns: x => new { x.ClinicId, x.PatientId },
                        principalTable: "Patients",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientSurgeries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SurgeryName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SurgeryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Hospital = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientSurgeries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientSurgeries_Patients_ClinicId_PatientId",
                        columns: x => new { x.ClinicId, x.PatientId },
                        principalTable: "Patients",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysiotherapyTreatmentMethods",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysiotherapyTreatmentMethods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Specialties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specialties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Muscles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BodyRegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Muscles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Muscles_BodyRegions_BodyRegionId",
                        column: x => x.BodyRegionId,
                        principalTable: "BodyRegions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MuscleToneScaleGrades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ScaleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NumericValue = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuscleToneScaleGrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MuscleToneScaleGrades_MuscleToneScales_ScaleId",
                        column: x => x.ScaleId,
                        principalTable: "MuscleToneScales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClinicSpecialties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SpecialtyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    ActivatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicSpecialties", x => x.Id);
                    table.UniqueConstraint("AK_ClinicSpecialties_ClinicId_Id", x => new { x.ClinicId, x.Id });
                    table.UniqueConstraint("AK_ClinicSpecialties_ClinicId_Id_IsEnabled", x => new { x.ClinicId, x.Id, x.IsEnabled });
                    table.ForeignKey(
                        name: "FK_ClinicSpecialties_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicSpecialties_Specialties_SpecialtyId",
                        column: x => x.SpecialtyId,
                        principalTable: "Specialties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Exercises",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OwnerScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("00000000-0000-0000-0000-000000000000")),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NormalizedName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Instructions = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    BodyRegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TargetMuscleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Equipment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exercises", x => x.Id);
                    table.UniqueConstraint("AK_Exercises_OwnerScopeId_Id", x => new { x.OwnerScopeId, x.Id });
                    table.CheckConstraint("CK_Exercises_OwnerScope", "([OwnerClinicId] IS NULL AND [OwnerScopeId] = '00000000-0000-0000-0000-000000000000') OR ([OwnerClinicId] IS NOT NULL AND [OwnerScopeId] = [OwnerClinicId])");
                    table.ForeignKey(
                        name: "FK_Exercises_BodyRegions_BodyRegionId",
                        column: x => x.BodyRegionId,
                        principalTable: "BodyRegions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Exercises_Clinics_OwnerClinicId",
                        column: x => x.OwnerClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Exercises_Muscles_TargetMuscleId",
                        column: x => x.TargetMuscleId,
                        principalTable: "Muscles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysiotherapyEpisodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicSpecialtyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicSpecialtyEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    MainComplaint = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ComplaintDescription = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    AffectedBodyRegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StartDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysiotherapyEpisodes", x => x.Id);
                    table.UniqueConstraint("AK_PhysiotherapyEpisodes_ClinicId_Id", x => new { x.ClinicId, x.Id });
                    table.ForeignKey(
                        name: "FK_PhysiotherapyEpisodes_BodyRegions_AffectedBodyRegionId",
                        column: x => x.AffectedBodyRegionId,
                        principalTable: "BodyRegions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysiotherapyEpisodes_ClinicSpecialties_ClinicId_ClinicSpecialtyId_ClinicSpecialtyEnabled",
                        columns: x => new { x.ClinicId, x.ClinicSpecialtyId, x.ClinicSpecialtyEnabled },
                        principalTable: "ClinicSpecialties",
                        principalColumns: new[] { "ClinicId", "Id", "IsEnabled" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysiotherapyEpisodes_Patients_ClinicId_PatientId",
                        columns: x => new { x.ClinicId, x.PatientId },
                        principalTable: "Patients",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysiotherapyEpisodes_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysiotherapyEpisodePrecautions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EpisodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Severity = table.Column<byte>(type: "tinyint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysiotherapyEpisodePrecautions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhysiotherapyEpisodePrecautions_PhysiotherapyEpisodes_ClinicId_EpisodeId",
                        columns: x => new { x.ClinicId, x.EpisodeId },
                        principalTable: "PhysiotherapyEpisodes",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysiotherapyTreatmentPlans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EpisodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    TreatmentStrategy = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    FrequencyPerWeek = table.Column<int>(type: "int", nullable: true),
                    ExpectedSessions = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysiotherapyTreatmentPlans", x => x.Id);
                    table.UniqueConstraint("AK_PhysiotherapyTreatmentPlans_ClinicId_EpisodeId_Id", x => new { x.ClinicId, x.EpisodeId, x.Id });
                    table.UniqueConstraint("AK_PhysiotherapyTreatmentPlans_ClinicId_Id", x => new { x.ClinicId, x.Id });
                    table.CheckConstraint("CK_PhysiotherapyTreatmentPlans_Version", "[VersionNumber] > 0");
                    table.ForeignKey(
                        name: "FK_PhysiotherapyTreatmentPlans_PhysiotherapyEpisodes_ClinicId_EpisodeId",
                        columns: x => new { x.ClinicId, x.EpisodeId },
                        principalTable: "PhysiotherapyEpisodes",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysiotherapyTreatmentPlans_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysiotherapySessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EpisodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TreatmentPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SessionNumber = table.Column<int>(type: "int", nullable: false),
                    AppointmentAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AssessmentNotes = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ImprovementRating = table.Column<byte>(type: "tinyint", nullable: true),
                    PainBefore = table.Column<byte>(type: "tinyint", nullable: true),
                    PainAfter = table.Column<byte>(type: "tinyint", nullable: true),
                    PreTreatmentEvaluation = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    PostTreatmentEvaluation = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    TreatmentSummary = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Recommendations = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    GeneralNotes = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysiotherapySessions", x => x.Id);
                    table.UniqueConstraint("AK_PhysiotherapySessions_ClinicId_EpisodeId_Id", x => new { x.ClinicId, x.EpisodeId, x.Id });
                    table.UniqueConstraint("AK_PhysiotherapySessions_ClinicId_Id", x => new { x.ClinicId, x.Id });
                    table.CheckConstraint("CK_PhysiotherapySessions_Improvement", "[ImprovementRating] IS NULL OR [ImprovementRating] BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_PhysiotherapySessions_Number", "[SessionNumber] > 0");
                    table.CheckConstraint("CK_PhysiotherapySessions_PainAfter", "[PainAfter] IS NULL OR [PainAfter] BETWEEN 0 AND 10");
                    table.CheckConstraint("CK_PhysiotherapySessions_PainBefore", "[PainBefore] IS NULL OR [PainBefore] BETWEEN 0 AND 10");
                    table.ForeignKey(
                        name: "FK_PhysiotherapySessions_PhysiotherapyEpisodes_ClinicId_EpisodeId",
                        columns: x => new { x.ClinicId, x.EpisodeId },
                        principalTable: "PhysiotherapyEpisodes",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysiotherapySessions_PhysiotherapyTreatmentPlans_ClinicId_EpisodeId_TreatmentPlanId",
                        columns: x => new { x.ClinicId, x.EpisodeId, x.TreatmentPlanId },
                        principalTable: "PhysiotherapyTreatmentPlans",
                        principalColumns: new[] { "ClinicId", "EpisodeId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysiotherapySessions_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysiotherapyTreatmentPlanGoals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TreatmentPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    TargetDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysiotherapyTreatmentPlanGoals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhysiotherapyTreatmentPlanGoals_PhysiotherapyTreatmentPlans_ClinicId_TreatmentPlanId",
                        columns: x => new { x.ClinicId, x.TreatmentPlanId },
                        principalTable: "PhysiotherapyTreatmentPlans",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HomeExercisePrescriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TreatmentPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExerciseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExerciseOwnerScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescribedDuringSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExerciseNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    InstructionsSnapshot = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Sets = table.Column<int>(type: "int", nullable: true),
                    Repetitions = table.Column<int>(type: "int", nullable: true),
                    HoldSeconds = table.Column<int>(type: "int", nullable: true),
                    Frequency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeExercisePrescriptions", x => x.Id);
                    table.CheckConstraint("CK_HomeExercisePrescriptions_ExerciseOwner", "[ExerciseOwnerScopeId] = '00000000-0000-0000-0000-000000000000' OR [ExerciseOwnerScopeId] = [ClinicId]");
                    table.CheckConstraint("CK_HomeExercisePrescriptions_Nonnegative", "([Sets] IS NULL OR [Sets] > 0) AND ([Repetitions] IS NULL OR [Repetitions] > 0) AND ([HoldSeconds] IS NULL OR [HoldSeconds] > 0)");
                    table.ForeignKey(
                        name: "FK_HomeExercisePrescriptions_Exercises_ExerciseOwnerScopeId_ExerciseId",
                        columns: x => new { x.ExerciseOwnerScopeId, x.ExerciseId },
                        principalTable: "Exercises",
                        principalColumns: new[] { "OwnerScopeId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomeExercisePrescriptions_PhysiotherapySessions_ClinicId_PrescribedDuringSessionId",
                        columns: x => new { x.ClinicId, x.PrescribedDuringSessionId },
                        principalTable: "PhysiotherapySessions",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomeExercisePrescriptions_PhysiotherapyTreatmentPlans_ClinicId_TreatmentPlanId",
                        columns: x => new { x.ClinicId, x.TreatmentPlanId },
                        principalTable: "PhysiotherapyTreatmentPlans",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysiotherapyAssessments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EpisodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssessmentType = table.Column<byte>(type: "tinyint", nullable: false),
                    AssessmentDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PainLevel = table.Column<byte>(type: "tinyint", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", maxLength: 6000, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysiotherapyAssessments", x => x.Id);
                    table.UniqueConstraint("AK_PhysiotherapyAssessments_ClinicId_EpisodeId_Id", x => new { x.ClinicId, x.EpisodeId, x.Id });
                    table.UniqueConstraint("AK_PhysiotherapyAssessments_ClinicId_Id", x => new { x.ClinicId, x.Id });
                    table.CheckConstraint("CK_PhysiotherapyAssessments_PainLevel", "[PainLevel] IS NULL OR [PainLevel] BETWEEN 0 AND 10");
                    table.ForeignKey(
                        name: "FK_PhysiotherapyAssessments_PhysiotherapyEpisodes_ClinicId_EpisodeId",
                        columns: x => new { x.ClinicId, x.EpisodeId },
                        principalTable: "PhysiotherapyEpisodes",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysiotherapyAssessments_PhysiotherapySessions_ClinicId_EpisodeId_SessionId",
                        columns: x => new { x.ClinicId, x.EpisodeId, x.SessionId },
                        principalTable: "PhysiotherapySessions",
                        principalColumns: new[] { "ClinicId", "EpisodeId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysiotherapyAssessments_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysiotherapySessionTreatments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TreatmentMethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DurationMinutes = table.Column<int>(type: "int", nullable: true),
                    Parameters = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysiotherapySessionTreatments", x => x.Id);
                    table.CheckConstraint("CK_PhysiotherapySessionTreatments_Duration", "[DurationMinutes] IS NULL OR [DurationMinutes] > 0");
                    table.ForeignKey(
                        name: "FK_PhysiotherapySessionTreatments_PhysiotherapySessions_ClinicId_SessionId",
                        columns: x => new { x.ClinicId, x.SessionId },
                        principalTable: "PhysiotherapySessions",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysiotherapySessionTreatments_PhysiotherapyTreatmentMethods_TreatmentMethodId",
                        column: x => x.TreatmentMethodId,
                        principalTable: "PhysiotherapyTreatmentMethods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MuscleStrengthMeasurements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssessmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MuscleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Side = table.Column<byte>(type: "tinyint", nullable: false),
                    StrengthGrade = table.Column<byte>(type: "tinyint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuscleStrengthMeasurements", x => x.Id);
                    table.CheckConstraint("CK_MuscleStrengthMeasurements_Grade", "[StrengthGrade] BETWEEN 0 AND 5");
                    table.ForeignKey(
                        name: "FK_MuscleStrengthMeasurements_Muscles_MuscleId",
                        column: x => x.MuscleId,
                        principalTable: "Muscles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MuscleStrengthMeasurements_PhysiotherapyAssessments_ClinicId_AssessmentId",
                        columns: x => new { x.ClinicId, x.AssessmentId },
                        principalTable: "PhysiotherapyAssessments",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MuscleToneMeasurements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssessmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MuscleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Side = table.Column<byte>(type: "tinyint", nullable: false),
                    ToneGradeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuscleToneMeasurements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MuscleToneMeasurements_MuscleToneScaleGrades_ToneGradeId",
                        column: x => x.ToneGradeId,
                        principalTable: "MuscleToneScaleGrades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MuscleToneMeasurements_Muscles_MuscleId",
                        column: x => x.MuscleId,
                        principalTable: "Muscles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MuscleToneMeasurements_PhysiotherapyAssessments_ClinicId_AssessmentId",
                        columns: x => new { x.ClinicId, x.AssessmentId },
                        principalTable: "PhysiotherapyAssessments",
                        principalColumns: new[] { "ClinicId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "BodyRegions",
                columns: new[] { "Id", "Code", "IsActive", "Name", "NameAr" },
                values: new object[,]
                {
                    { new Guid("a2000000-0000-0000-0000-000000000001"), "HEAD_NECK", true, "Head and Neck", null },
                    { new Guid("a2000000-0000-0000-0000-000000000002"), "SHOULDER", true, "Shoulder", null },
                    { new Guid("a2000000-0000-0000-0000-000000000003"), "UPPER_LIMB", true, "Upper Limb", null },
                    { new Guid("a2000000-0000-0000-0000-000000000004"), "SPINE", true, "Spine", null },
                    { new Guid("a2000000-0000-0000-0000-000000000005"), "HIP_PELVIS", true, "Hip and Pelvis", null },
                    { new Guid("a2000000-0000-0000-0000-000000000006"), "LOWER_LIMB", true, "Lower Limb", null }
                });

            migrationBuilder.InsertData(
                table: "PhysiotherapyTreatmentMethods",
                columns: new[] { "Id", "Code", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("a3000000-0000-0000-0000-000000000001"), "MANUAL_THERAPY", null, true, "Manual Therapy" },
                    { new Guid("a3000000-0000-0000-0000-000000000002"), "THERAPEUTIC_EXERCISES", null, true, "Therapeutic Exercises" },
                    { new Guid("a3000000-0000-0000-0000-000000000003"), "ELECTRICAL_STIMULATION", null, true, "Electrical Stimulation" },
                    { new Guid("a3000000-0000-0000-0000-000000000004"), "ULTRASOUND_THERAPY", null, true, "Ultrasound Therapy" },
                    { new Guid("a3000000-0000-0000-0000-000000000005"), "HEAT_THERAPY", null, true, "Heat Therapy" }
                });

            migrationBuilder.InsertData(
                table: "Specialties",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[] { new Guid("a1000000-0000-0000-0000-000000000001"), "PHYSIOTHERAPY", true, "Physiotherapy" });

            migrationBuilder.InsertData(
                table: "Muscles",
                columns: new[] { "Id", "BodyRegionId", "Code", "IsActive", "Name", "NameAr" },
                values: new object[,]
                {
                    { new Guid("a2100000-0000-0000-0000-000000000001"), new Guid("a2000000-0000-0000-0000-000000000002"), "TRAPEZIUS", true, "Trapezius", null },
                    { new Guid("a2100000-0000-0000-0000-000000000002"), new Guid("a2000000-0000-0000-0000-000000000002"), "DELTOID", true, "Deltoid", null },
                    { new Guid("a2100000-0000-0000-0000-000000000003"), new Guid("a2000000-0000-0000-0000-000000000003"), "BICEPS_BRACHII", true, "Biceps brachii", null },
                    { new Guid("a2100000-0000-0000-0000-000000000004"), new Guid("a2000000-0000-0000-0000-000000000003"), "TRICEPS_BRACHII", true, "Triceps brachii", null },
                    { new Guid("a2100000-0000-0000-0000-000000000005"), new Guid("a2000000-0000-0000-0000-000000000002"), "PECTORALIS_MAJOR", true, "Pectoralis major", null },
                    { new Guid("a2100000-0000-0000-0000-000000000006"), new Guid("a2000000-0000-0000-0000-000000000004"), "LATISSIMUS_DORSI", true, "Latissimus dorsi", null },
                    { new Guid("a2100000-0000-0000-0000-000000000007"), new Guid("a2000000-0000-0000-0000-000000000006"), "RECTUS_FEMORIS", true, "Rectus femoris", null },
                    { new Guid("a2100000-0000-0000-0000-000000000008"), new Guid("a2000000-0000-0000-0000-000000000006"), "BICEPS_FEMORIS", true, "Biceps femoris", null },
                    { new Guid("a2100000-0000-0000-0000-000000000009"), new Guid("a2000000-0000-0000-0000-000000000006"), "GASTROCNEMIUS", true, "Gastrocnemius", null },
                    { new Guid("a2100000-0000-0000-0000-000000000010"), new Guid("a2000000-0000-0000-0000-000000000005"), "GLUTEUS_MAXIMUS", true, "Gluteus maximus", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BodyRegions_Code",
                table: "BodyRegions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClinicSpecialties_ClinicId_SpecialtyId",
                table: "ClinicSpecialties",
                columns: new[] { "ClinicId", "SpecialtyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClinicSpecialties_SpecialtyId",
                table: "ClinicSpecialties",
                column: "SpecialtyId");

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_BodyRegionId",
                table: "Exercises",
                column: "BodyRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_OwnerClinicId_NormalizedName",
                table: "Exercises",
                columns: new[] { "OwnerClinicId", "NormalizedName" },
                unique: true,
                filter: "[OwnerClinicId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_TargetMuscleId",
                table: "Exercises",
                column: "TargetMuscleId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeExercisePrescriptions_ClinicId",
                table: "HomeExercisePrescriptions",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeExercisePrescriptions_ClinicId_PrescribedDuringSessionId",
                table: "HomeExercisePrescriptions",
                columns: new[] { "ClinicId", "PrescribedDuringSessionId" });

            migrationBuilder.CreateIndex(
                name: "IX_HomeExercisePrescriptions_ClinicId_TreatmentPlanId",
                table: "HomeExercisePrescriptions",
                columns: new[] { "ClinicId", "TreatmentPlanId" });

            migrationBuilder.CreateIndex(
                name: "IX_HomeExercisePrescriptions_ExerciseOwnerScopeId_ExerciseId",
                table: "HomeExercisePrescriptions",
                columns: new[] { "ExerciseOwnerScopeId", "ExerciseId" });

            migrationBuilder.CreateIndex(
                name: "IX_Muscles_BodyRegionId",
                table: "Muscles",
                column: "BodyRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Muscles_Code",
                table: "Muscles",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MuscleStrengthMeasurements_AssessmentId_MuscleId_Side",
                table: "MuscleStrengthMeasurements",
                columns: new[] { "AssessmentId", "MuscleId", "Side" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MuscleStrengthMeasurements_ClinicId",
                table: "MuscleStrengthMeasurements",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_MuscleStrengthMeasurements_ClinicId_AssessmentId",
                table: "MuscleStrengthMeasurements",
                columns: new[] { "ClinicId", "AssessmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_MuscleStrengthMeasurements_MuscleId",
                table: "MuscleStrengthMeasurements",
                column: "MuscleId");

            migrationBuilder.CreateIndex(
                name: "IX_MuscleToneMeasurements_AssessmentId_MuscleId_Side",
                table: "MuscleToneMeasurements",
                columns: new[] { "AssessmentId", "MuscleId", "Side" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MuscleToneMeasurements_ClinicId",
                table: "MuscleToneMeasurements",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_MuscleToneMeasurements_ClinicId_AssessmentId",
                table: "MuscleToneMeasurements",
                columns: new[] { "ClinicId", "AssessmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_MuscleToneMeasurements_MuscleId",
                table: "MuscleToneMeasurements",
                column: "MuscleId");

            migrationBuilder.CreateIndex(
                name: "IX_MuscleToneMeasurements_ToneGradeId",
                table: "MuscleToneMeasurements",
                column: "ToneGradeId");

            migrationBuilder.CreateIndex(
                name: "IX_MuscleToneScaleGrades_ScaleId_Code",
                table: "MuscleToneScaleGrades",
                columns: new[] { "ScaleId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MuscleToneScaleGrades_ScaleId_SortOrder",
                table: "MuscleToneScaleGrades",
                columns: new[] { "ScaleId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MuscleToneScales_Code",
                table: "MuscleToneScales",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientFamilyHistories_ClinicId",
                table: "PatientFamilyHistories",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientFamilyHistories_ClinicId_PatientId",
                table: "PatientFamilyHistories",
                columns: new[] { "ClinicId", "PatientId" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicalConditions_ClinicId",
                table: "PatientMedicalConditions",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicalConditions_ClinicId_PatientId",
                table: "PatientMedicalConditions",
                columns: new[] { "ClinicId", "PatientId" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedications_ClinicId",
                table: "PatientMedications",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedications_ClinicId_PatientId",
                table: "PatientMedications",
                columns: new[] { "ClinicId", "PatientId" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientSurgeries_ClinicId",
                table: "PatientSurgeries",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientSurgeries_ClinicId_PatientId",
                table: "PatientSurgeries",
                columns: new[] { "ClinicId", "PatientId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyAssessments_ClinicId_EpisodeId",
                table: "PhysiotherapyAssessments",
                columns: new[] { "ClinicId", "EpisodeId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyAssessments_ClinicId_EpisodeId_SessionId",
                table: "PhysiotherapyAssessments",
                columns: new[] { "ClinicId", "EpisodeId", "SessionId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyAssessments_CreatedByUserId",
                table: "PhysiotherapyAssessments",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyEpisodePrecautions_ClinicId",
                table: "PhysiotherapyEpisodePrecautions",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyEpisodePrecautions_ClinicId_EpisodeId",
                table: "PhysiotherapyEpisodePrecautions",
                columns: new[] { "ClinicId", "EpisodeId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyEpisodes_AffectedBodyRegionId",
                table: "PhysiotherapyEpisodes",
                column: "AffectedBodyRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyEpisodes_ClinicId_ClinicSpecialtyId_ClinicSpecialtyEnabled",
                table: "PhysiotherapyEpisodes",
                columns: new[] { "ClinicId", "ClinicSpecialtyId", "ClinicSpecialtyEnabled" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyEpisodes_ClinicId_PatientId",
                table: "PhysiotherapyEpisodes",
                columns: new[] { "ClinicId", "PatientId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyEpisodes_CreatedByUserId",
                table: "PhysiotherapyEpisodes",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapySessions_ClinicId_EpisodeId_SessionNumber",
                table: "PhysiotherapySessions",
                columns: new[] { "ClinicId", "EpisodeId", "SessionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapySessions_ClinicId_EpisodeId_TreatmentPlanId",
                table: "PhysiotherapySessions",
                columns: new[] { "ClinicId", "EpisodeId", "TreatmentPlanId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapySessions_CreatedByUserId",
                table: "PhysiotherapySessions",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapySessionTreatments_ClinicId",
                table: "PhysiotherapySessionTreatments",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapySessionTreatments_ClinicId_SessionId",
                table: "PhysiotherapySessionTreatments",
                columns: new[] { "ClinicId", "SessionId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapySessionTreatments_TreatmentMethodId",
                table: "PhysiotherapySessionTreatments",
                column: "TreatmentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyTreatmentMethods_Code",
                table: "PhysiotherapyTreatmentMethods",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyTreatmentPlanGoals_ClinicId",
                table: "PhysiotherapyTreatmentPlanGoals",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyTreatmentPlanGoals_ClinicId_TreatmentPlanId",
                table: "PhysiotherapyTreatmentPlanGoals",
                columns: new[] { "ClinicId", "TreatmentPlanId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyTreatmentPlans_ClinicId_EpisodeId_VersionNumber",
                table: "PhysiotherapyTreatmentPlans",
                columns: new[] { "ClinicId", "EpisodeId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhysiotherapyTreatmentPlans_CreatedByUserId",
                table: "PhysiotherapyTreatmentPlans",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Specialties_Code",
                table: "Specialties",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HomeExercisePrescriptions");

            migrationBuilder.DropTable(
                name: "MuscleStrengthMeasurements");

            migrationBuilder.DropTable(
                name: "MuscleToneMeasurements");

            migrationBuilder.DropTable(
                name: "PatientFamilyHistories");

            migrationBuilder.DropTable(
                name: "PatientMedicalConditions");

            migrationBuilder.DropTable(
                name: "PatientMedications");

            migrationBuilder.DropTable(
                name: "PatientSurgeries");

            migrationBuilder.DropTable(
                name: "PhysiotherapyEpisodePrecautions");

            migrationBuilder.DropTable(
                name: "PhysiotherapySessionTreatments");

            migrationBuilder.DropTable(
                name: "PhysiotherapyTreatmentPlanGoals");

            migrationBuilder.DropTable(
                name: "Exercises");

            migrationBuilder.DropTable(
                name: "MuscleToneScaleGrades");

            migrationBuilder.DropTable(
                name: "PhysiotherapyAssessments");

            migrationBuilder.DropTable(
                name: "PhysiotherapyTreatmentMethods");

            migrationBuilder.DropTable(
                name: "Muscles");

            migrationBuilder.DropTable(
                name: "MuscleToneScales");

            migrationBuilder.DropTable(
                name: "PhysiotherapySessions");

            migrationBuilder.DropTable(
                name: "PhysiotherapyTreatmentPlans");

            migrationBuilder.DropTable(
                name: "PhysiotherapyEpisodes");

            migrationBuilder.DropTable(
                name: "BodyRegions");

            migrationBuilder.DropTable(
                name: "ClinicSpecialties");

            migrationBuilder.DropTable(
                name: "Specialties");
        }
    }
}
