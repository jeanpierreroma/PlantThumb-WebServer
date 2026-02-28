using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlantThumb.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Vegetables",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceVegetableId = table.Column<int>(type: "integer", nullable: true),
                    VegetableCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CatalogId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ThumbnailImage = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    SeedDepth = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    GerminationSoilTemp = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DaysToGermination = table.Column<int>(type: "integer", nullable: false),
                    SowIndoors = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    SowOutdoors = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PhRange = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    GrowingSoilTemp = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SpacingBeds = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Watering = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Light = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    GoodCompanions = table.Column<string>(type: "text", nullable: false),
                    BadCompanions = table.Column<string>(type: "text", nullable: false),
                    SowingDescription = table.Column<string>(type: "text", nullable: true),
                    GrowingDescription = table.Column<string>(type: "text", nullable: false),
                    HarvestDescription = table.Column<string>(type: "text", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: true),
                    Season = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DaysToHarvestSeeds = table.Column<int>(type: "integer", nullable: false),
                    DaysToHarvestSeedlings = table.Column<int>(type: "integer", nullable: false),
                    HealthBenefits = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vegetables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VegetableId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Symptoms = table.Column<string>(type: "text", nullable: false),
                    Treatment = table.Column<string>(type: "text", nullable: false),
                    Photo = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pests_Vegetables_VegetableId",
                        column: x => x.VegetableId,
                        principalTable: "Vegetables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pests_Name",
                table: "Pests",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Pests_VegetableId",
                table: "Pests",
                column: "VegetableId");

            migrationBuilder.CreateIndex(
                name: "IX_Vegetables_Name",
                table: "Vegetables",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Vegetables_SourceVegetableId",
                table: "Vegetables",
                column: "SourceVegetableId");

            migrationBuilder.CreateIndex(
                name: "IX_Vegetables_VegetableCode",
                table: "Vegetables",
                column: "VegetableCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pests");

            migrationBuilder.DropTable(
                name: "Vegetables");
        }
    }
}
