using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class add_employee_relation_to_prospect_risk_evaluation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "prospect_risk_evaluation",
                newName: "registered_by_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_prospect_risk_evaluation_registered_by_employee_id",
                table: "prospect_risk_evaluation",
                column: "registered_by_employee_id");

            migrationBuilder.AddForeignKey(
                name: "FK_prospect_risk_evaluation_registered_by_employee",
                table: "prospect_risk_evaluation",
                column: "registered_by_employee_id",
                principalTable: "employees",
                principalColumn: "employee_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_prospect_risk_evaluation_registered_by_employee",
                table: "prospect_risk_evaluation");

            migrationBuilder.DropIndex(
                name: "IX_prospect_risk_evaluation_registered_by_employee_id",
                table: "prospect_risk_evaluation");

            migrationBuilder.RenameColumn(
                name: "registered_by_employee_id",
                table: "prospect_risk_evaluation",
                newName: "user_id");
        }
    }
}
