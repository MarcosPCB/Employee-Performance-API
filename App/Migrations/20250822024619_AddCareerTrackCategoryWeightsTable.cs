using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EPAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddCareerTrackCategoryWeightsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CareerTrackCategoryWeights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CareerTrackName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EvaluationCategoryId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareerTrackCategoryWeights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CareerTrackCategoryWeights_EvaluationCategories_EvaluationCategoryId",
                        column: x => x.EvaluationCategoryId,
                        principalTable: "EvaluationCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CareerTrackCategoryWeights_EvaluationCategoryId",
                table: "CareerTrackCategoryWeights",
                column: "EvaluationCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CareerTrackCategoryWeights");
        }
    }
}
