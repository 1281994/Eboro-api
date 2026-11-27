using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class move_credit_evaluation_to_customer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                newName: "ProspectId");

            migrationBuilder.RenameIndex(
                name: "IX_quantitative_evaluations_prospect_id",
                table: "quantitative_evaluations",
                newName: "IX_quantitative_evaluations_ProspectId");

            migrationBuilder.RenameColumn(
                name: "prospect_id",
                table: "qualitative_evaluations",
                newName: "ProspectId");

            migrationBuilder.RenameIndex(
                name: "IX_qualitative_evaluations_prospect_id",
                table: "qualitative_evaluations",
                newName: "IX_qualitative_evaluations_ProspectId");

            migrationBuilder.AlterColumn<int>(
                name: "ProspectId",
                table: "quantitative_evaluations",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "customer_id",
                table: "quantitative_evaluations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "ProspectId",
                table: "qualitative_evaluations",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "customer_id",
                table: "qualitative_evaluations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_quantitative_evaluations_customer_id",
                table: "quantitative_evaluations",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_evaluations_customer_id",
                table: "qualitative_evaluations",
                column: "customer_id");

            migrationBuilder.AddForeignKey(
                name: "FK_qualitative_evaluations_prospects_ProspectId",
                table: "qualitative_evaluations",
                column: "ProspectId",
                principalTable: "prospects",
                principalColumn: "prospect_id");

            migrationBuilder.AddForeignKey(
                name: "fk_qualitative_evaluations_customer_id",
                table: "qualitative_evaluations",
                column: "customer_id",
                principalTable: "customers",
                principalColumn: "customer_id");

            migrationBuilder.AddForeignKey(
                name: "FK_quantitative_evaluations_prospects_ProspectId",
                table: "quantitative_evaluations",
                column: "ProspectId",
                principalTable: "prospects",
                principalColumn: "prospect_id");

            migrationBuilder.AddForeignKey(
                name: "fk_quantitative_evaluations_customer_id",
                table: "quantitative_evaluations",
                column: "customer_id",
                principalTable: "customers",
                principalColumn: "customer_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_qualitative_evaluations_prospects_ProspectId",
                table: "qualitative_evaluations");

            migrationBuilder.DropForeignKey(
                name: "fk_qualitative_evaluations_customer_id",
                table: "qualitative_evaluations");

            migrationBuilder.DropForeignKey(
                name: "FK_quantitative_evaluations_prospects_ProspectId",
                table: "quantitative_evaluations");

            migrationBuilder.DropForeignKey(
                name: "fk_quantitative_evaluations_customer_id",
                table: "quantitative_evaluations");

            migrationBuilder.DropIndex(
                name: "IX_quantitative_evaluations_customer_id",
                table: "quantitative_evaluations");

            migrationBuilder.DropIndex(
                name: "IX_qualitative_evaluations_customer_id",
                table: "qualitative_evaluations");

            migrationBuilder.DropColumn(
                name: "customer_id",
                table: "quantitative_evaluations");

            migrationBuilder.DropColumn(
                name: "customer_id",
                table: "qualitative_evaluations");

            migrationBuilder.RenameColumn(
                name: "ProspectId",
                table: "quantitative_evaluations",
                newName: "prospect_id");

            migrationBuilder.RenameIndex(
                name: "IX_quantitative_evaluations_ProspectId",
                table: "quantitative_evaluations",
                newName: "IX_quantitative_evaluations_prospect_id");

            migrationBuilder.RenameColumn(
                name: "ProspectId",
                table: "qualitative_evaluations",
                newName: "prospect_id");

            migrationBuilder.RenameIndex(
                name: "IX_qualitative_evaluations_ProspectId",
                table: "qualitative_evaluations",
                newName: "IX_qualitative_evaluations_prospect_id");

            migrationBuilder.AlterColumn<int>(
                name: "prospect_id",
                table: "quantitative_evaluations",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "prospect_id",
                table: "qualitative_evaluations",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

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
    }
}
