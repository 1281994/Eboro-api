using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class add_entities_of_risk_evaluations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "risk_level_catalog",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    minimum_score = table.Column<int>(type: "integer", nullable: false),
                    maximum_score = table.Column<int>(type: "integer", nullable: false),
                    due_diligence_type = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_risk_level_catalog_id", x => x.id);
                    table.CheckConstraint("ck_risk_level_catalog_max_greater_than_min", "minimum_score <= maximum_score");
                });

            migrationBuilder.CreateTable(
                name: "risk_parameter_catalog",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    description = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_risk_catalog_parameter_id", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "prospect_risk_evaluation",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    prospect_id = table.Column<int>(type: "integer", nullable: false),
                    evaluation_date = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false),
                    total_score = table.Column<int>(type: "integer", nullable: false),
                    risk_level_id = table.Column<int>(type: "integer", nullable: false),
                    observations = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    user_id = table.Column<int>(type: "integer", nullable: true),
                    registered_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_prospect_risk_evaluation_id", x => x.id);
                    table.ForeignKey(
                        name: "FK_prospect_risk_evaluation_prospect",
                        column: x => x.prospect_id,
                        principalTable: "prospects",
                        principalColumn: "prospect_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_prospect_risk_evaluation_risk_level",
                        column: x => x.risk_level_id,
                        principalTable: "risk_level_catalog",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "risk_option_catalog",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    parameter_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    value = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_risk_catalog_option_id", x => x.id);
                    table.ForeignKey(
                        name: "fk_risk_catalog_option_parameter_id",
                        column: x => x.parameter_id,
                        principalTable: "risk_parameter_catalog",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "prospect_risk_evaluation_detail",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    evaluation_id = table.Column<int>(type: "integer", nullable: false),
                    parameter_id = table.Column<int>(type: "integer", nullable: false),
                    option_id = table.Column<int>(type: "integer", nullable: false),
                    score = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_prospect_risk_evaluation_detail_id", x => x.id);
                    table.ForeignKey(
                        name: "fk_prospect_risk_evaluation_detail_detail_evaluation_id",
                        column: x => x.evaluation_id,
                        principalTable: "prospect_risk_evaluation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_prospect_risk_evaluation_detail_detail_option_id",
                        column: x => x.option_id,
                        principalTable: "risk_option_catalog",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_prospect_risk_evaluation_detail_detail_parameter_id",
                        column: x => x.parameter_id,
                        principalTable: "risk_parameter_catalog",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_prospect_risk_evaluation_prospect_id",
                table: "prospect_risk_evaluation",
                column: "prospect_id");

            migrationBuilder.CreateIndex(
                name: "IX_prospect_risk_evaluation_risk_level_id",
                table: "prospect_risk_evaluation",
                column: "risk_level_id");

            migrationBuilder.CreateIndex(
                name: "IX_prospect_risk_evaluation_detail_option_id",
                table: "prospect_risk_evaluation_detail",
                column: "option_id");

            migrationBuilder.CreateIndex(
                name: "IX_prospect_risk_evaluation_detail_parameter_id",
                table: "prospect_risk_evaluation_detail",
                column: "parameter_id");

            migrationBuilder.CreateIndex(
                name: "uq_prospect_risk_evaluation_detail_evaluation_id_parameter_id",
                table: "prospect_risk_evaluation_detail",
                columns: new[] { "evaluation_id", "parameter_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uk_risk_level_catalog_name",
                table: "risk_level_catalog",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uk_risk_option_catalog_parameter_id_nombre",
                table: "risk_option_catalog",
                columns: new[] { "parameter_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uk_risk_parameter_catalog_name",
                table: "risk_parameter_catalog",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "prospect_risk_evaluation_detail");

            migrationBuilder.DropTable(
                name: "prospect_risk_evaluation");

            migrationBuilder.DropTable(
                name: "risk_option_catalog");

            migrationBuilder.DropTable(
                name: "risk_level_catalog");

            migrationBuilder.DropTable(
                name: "risk_parameter_catalog");
        }
    }
}
