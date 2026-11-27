using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class add_minimum_and_maximum_score_to_risk_level_catalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "maximum_score",
                table: "risk_level_catalog",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "minimum_score",
                table: "risk_level_catalog",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "ck_risk_level_catalog_max_greater_than_min",
                table: "risk_level_catalog",
                sql: "minimum_score <= maximum_score");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_risk_level_catalog_max_greater_than_min",
                table: "risk_level_catalog");

            migrationBuilder.DropColumn(
                name: "maximum_score",
                table: "risk_level_catalog");

            migrationBuilder.DropColumn(
                name: "minimum_score",
                table: "risk_level_catalog");
        }
    }
}
