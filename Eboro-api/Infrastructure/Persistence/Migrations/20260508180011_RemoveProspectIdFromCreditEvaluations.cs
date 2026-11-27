using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProspectIdFromCreditEvaluations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_qualitative_evaluations_prospects_ProspectId",
                table: "qualitative_evaluations");

            migrationBuilder.DropForeignKey(
                name: "FK_quantitative_evaluations_prospects_ProspectId",
                table: "quantitative_evaluations");

            migrationBuilder.DropIndex(
                name: "IX_quantitative_evaluations_ProspectId",
                table: "quantitative_evaluations");

            migrationBuilder.DropIndex(
                name: "IX_qualitative_evaluations_ProspectId",
                table: "qualitative_evaluations");

            migrationBuilder.DropColumn(
                name: "ProspectId",
                table: "quantitative_evaluations");

            migrationBuilder.DropColumn(
                name: "ProspectId",
                table: "qualitative_evaluations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProspectId",
                table: "quantitative_evaluations",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProspectId",
                table: "qualitative_evaluations",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_quantitative_evaluations_ProspectId",
                table: "quantitative_evaluations",
                column: "ProspectId");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_evaluations_ProspectId",
                table: "qualitative_evaluations",
                column: "ProspectId");

            migrationBuilder.AddForeignKey(
                name: "FK_qualitative_evaluations_prospects_ProspectId",
                table: "qualitative_evaluations",
                column: "ProspectId",
                principalTable: "prospects",
                principalColumn: "prospect_id");

            migrationBuilder.AddForeignKey(
                name: "FK_quantitative_evaluations_prospects_ProspectId",
                table: "quantitative_evaluations",
                column: "ProspectId",
                principalTable: "prospects",
                principalColumn: "prospect_id");
        }
    }
}
