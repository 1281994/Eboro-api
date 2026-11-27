using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MoveMacroCriterionWeightToOwnTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "macro_criterion_weight",
                columns: table => new
                {
                    weight_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    min_amount = table.Column<int>(type: "integer", nullable: false),
                    max_amount = table.Column<int>(type: "integer", nullable: false),
                    percentage_weight = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    macro_criterion_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    state = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_macro_criterion_weight_id", x => x.weight_id);
                    table.CheckConstraint("ck_macro_criterion_weight_amount_range", "min_amount <= max_amount");
                    table.CheckConstraint("ck_macro_criterion_weight_percentage_weight", "percentage_weight >= 0 and percentage_weight <= 100");
                    table.ForeignKey(
                        name: "fk_macro_criterion_weight_macro_criterion_id",
                        column: x => x.macro_criterion_id,
                        principalTable: "macro_criteria",
                        principalColumn: "macro_criterion_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_macro_criterion_weight_macro_criterion_id",
                table: "macro_criterion_weight",
                column: "macro_criterion_id");

            migrationBuilder.Sql(@"
                INSERT INTO macro_criterion_weight
                    (min_amount, max_amount, percentage_weight, macro_criterion_id, created_at, state)
                SELECT
                    0,
                    2147483647,
                    mc.percentage_weight,
                    mc.macro_criterion_id,
                    now(),
                    true
                FROM macro_criteria mc
                WHERE mc.percentage_weight IS NOT NULL;
            ");

            migrationBuilder.DropColumn(
                name: "percentage_weight",
                table: "macro_criteria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "percentage_weight",
                table: "macro_criteria",
                type: "numeric(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE macro_criteria mc
                SET percentage_weight = src.percentage_weight
                FROM (
                    SELECT DISTINCT ON (macro_criterion_id)
                        macro_criterion_id,
                        percentage_weight
                    FROM macro_criterion_weight
                    WHERE state = true
                    ORDER BY macro_criterion_id, created_at DESC
                ) src
                WHERE src.macro_criterion_id = mc.macro_criterion_id;
            ");

            migrationBuilder.DropTable(
                name: "macro_criterion_weight");
        }
    }
}
