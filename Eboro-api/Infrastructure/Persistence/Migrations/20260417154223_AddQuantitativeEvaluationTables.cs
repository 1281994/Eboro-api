using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddQuantitativeEvaluationTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<short>(
                name: "evaluation_function",
                table: "macro_criteria",
                type: "smallint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "quantitative_evaluations",
                columns: table => new
                {
                    quantitative_evaluation_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    customer_id = table.Column<int>(type: "integer", nullable: false),
                    evaluation_date = table.Column<DateOnly>(type: "date", nullable: false),
                    total_positive = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    total_negative = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    net_cash_flow = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    payment_capacity = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    analyst_assessment = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_quantitative_evaluation_id", x => x.quantitative_evaluation_id);
                    table.ForeignKey(
                        name: "fk_quantitative_evaluations_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "customer_id");
                });

            migrationBuilder.CreateTable(
                name: "quantitative_evaluation_details",
                columns: table => new
                {
                    quantitative_evaluation_detail_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    quantitative_evaluation_id = table.Column<int>(type: "integer", nullable: false),
                    macro_criterion_id = table.Column<int>(type: "integer", nullable: false),
                    received_value = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_quantitative_evaluation_detail_id", x => x.quantitative_evaluation_detail_id);
                    table.ForeignKey(
                        name: "fk_quantitative_evaluation_details_macro_criterion_id",
                        column: x => x.macro_criterion_id,
                        principalTable: "macro_criteria",
                        principalColumn: "macro_criterion_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_quantitative_evaluation_details_quantitative_evaluation_id",
                        column: x => x.quantitative_evaluation_id,
                        principalTable: "quantitative_evaluations",
                        principalColumn: "quantitative_evaluation_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_quantitative_evaluation_details_macro_criterion_id",
                table: "quantitative_evaluation_details",
                column: "macro_criterion_id");

            migrationBuilder.CreateIndex(
                name: "IX_quantitative_evaluation_details_quantitative_evaluation_id",
                table: "quantitative_evaluation_details",
                column: "quantitative_evaluation_id");

            migrationBuilder.CreateIndex(
                name: "IX_quantitative_evaluations_customer_id",
                table: "quantitative_evaluations",
                column: "customer_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "quantitative_evaluation_details");

            migrationBuilder.DropTable(
                name: "quantitative_evaluations");

            migrationBuilder.DropColumn(
                name: "evaluation_function",
                table: "macro_criteria");
        }
    }
}
