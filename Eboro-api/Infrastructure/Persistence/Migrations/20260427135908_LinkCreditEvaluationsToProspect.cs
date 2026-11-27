using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LinkCreditEvaluationsToProspect : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_qualitative_evaluations_customer_id",
                table: "qualitative_evaluations");

            migrationBuilder.DropForeignKey(
                name: "fk_quantitative_evaluations_customer_id",
                table: "quantitative_evaluations");

            migrationBuilder.RenameColumn(
                name: "customer_id",
                table: "quantitative_evaluations",
                newName: "prospect_id");

            migrationBuilder.RenameIndex(
                name: "IX_quantitative_evaluations_customer_id",
                table: "quantitative_evaluations",
                newName: "IX_quantitative_evaluations_prospect_id");

            migrationBuilder.RenameColumn(
                name: "customer_id",
                table: "qualitative_evaluations",
                newName: "prospect_id");

            migrationBuilder.RenameIndex(
                name: "IX_qualitative_evaluations_customer_id",
                table: "qualitative_evaluations",
                newName: "IX_qualitative_evaluations_prospect_id");

            migrationBuilder.AddForeignKey(
                name: "fk_qualitative_evaluations_prospect_id",
                table: "qualitative_evaluations",
                column: "prospect_id",
                principalTable: "prospects",
                principalColumn: "prospect_id");

            migrationBuilder.AddForeignKey(
                name: "fk_quantitative_evaluations_prospect_id",
                table: "quantitative_evaluations",
                column: "prospect_id",
                principalTable: "prospects",
                principalColumn: "prospect_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_qualitative_evaluations_prospect_id",
                table: "qualitative_evaluations");

            migrationBuilder.DropForeignKey(
                name: "fk_quantitative_evaluations_prospect_id",
                table: "quantitative_evaluations");

            migrationBuilder.RenameColumn(
                name: "prospect_id",
                table: "quantitative_evaluations",
                newName: "customer_id");

            migrationBuilder.RenameIndex(
                name: "IX_quantitative_evaluations_prospect_id",
                table: "quantitative_evaluations",
                newName: "IX_quantitative_evaluations_customer_id");

            migrationBuilder.RenameColumn(
                name: "prospect_id",
                table: "qualitative_evaluations",
                newName: "customer_id");

            migrationBuilder.RenameIndex(
                name: "IX_qualitative_evaluations_prospect_id",
                table: "qualitative_evaluations",
                newName: "IX_qualitative_evaluations_customer_id");

            migrationBuilder.AddForeignKey(
                name: "fk_qualitative_evaluations_customer_id",
                table: "qualitative_evaluations",
                column: "customer_id",
                principalTable: "customers",
                principalColumn: "customer_id");

            migrationBuilder.AddForeignKey(
                name: "fk_quantitative_evaluations_customer_id",
                table: "quantitative_evaluations",
                column: "customer_id",
                principalTable: "customers",
                principalColumn: "customer_id");
        }
    }
}
