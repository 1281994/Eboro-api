using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNewQualitativeCatalogTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "consulted_sources",
                columns: table => new
                {
                    consulted_source_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    source = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consulted_source_id", x => x.consulted_source_id);
                });

            migrationBuilder.CreateTable(
                name: "equivalence_scales",
                columns: table => new
                {
                    equivalence_scale_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    legend = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    numeric_value = table.Column<short>(type: "smallint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_equivalence_scale_id", x => x.equivalence_scale_id);
                });

            migrationBuilder.CreateTable(
                name: "macro_criteria",
                columns: table => new
                {
                    macro_criterion_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    variable_type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    observation = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_macro_criterion_id", x => x.macro_criterion_id);
                });

            migrationBuilder.CreateTable(
                name: "qualitative_evaluations",
                columns: table => new
                {
                    qualitative_evaluation_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    customer_id = table.Column<int>(type: "integer", nullable: false),
                    evaluation_date = table.Column<DateOnly>(type: "date", nullable: false),
                    total_weight = table.Column<short>(type: "smallint", nullable: true),
                    total_rating = table.Column<double>(type: "double precision", nullable: true),
                    assessment = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_qualitative_evaluation_id", x => x.qualitative_evaluation_id);
                    table.ForeignKey(
                        name: "fk_qualitative_evaluations_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "customer_id");
                });

            migrationBuilder.CreateTable(
                name: "questionnaires",
                columns: table => new
                {
                    questionnaire_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    questionnaire_code = table.Column<long>(type: "bigint", nullable: false),
                    questionnaire_type = table.Column<short>(type: "smallint", nullable: false),
                    create_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    update_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_questionnaire_questionnaire_id", x => x.questionnaire_id);
                });

            migrationBuilder.CreateTable(
                name: "macro_criterion_questions",
                columns: table => new
                {
                    macro_criterion_question_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    consulted_source_id = table.Column<int>(type: "integer", nullable: false),
                    number = table.Column<int>(type: "integer", nullable: false),
                    question = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    level = table.Column<short>(type: "smallint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_macro_criterion_question_id", x => x.macro_criterion_question_id);
                    table.ForeignKey(
                        name: "fk_macro_criterion_questions_consulted_source_id",
                        column: x => x.consulted_source_id,
                        principalTable: "consulted_sources",
                        principalColumn: "consulted_source_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "qualitative_analyses",
                columns: table => new
                {
                    qualitative_analysis_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    macro_criterion_id = table.Column<int>(type: "integer", nullable: false),
                    questionnaire_id = table.Column<long>(type: "bigint", nullable: false),
                    analysis_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    analysis_date = table.Column<DateOnly>(type: "date", nullable: false),
                    percentage_weight = table.Column<double>(type: "double precision", nullable: false),
                    average_score = table.Column<double>(type: "double precision", nullable: false),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_qualitative_analysis_id", x => x.qualitative_analysis_id);
                    table.ForeignKey(
                        name: "fk_qualitative_analyses_macro_criterion_id",
                        column: x => x.macro_criterion_id,
                        principalTable: "macro_criteria",
                        principalColumn: "macro_criterion_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_qualitative_analyses_questionnaire_id",
                        column: x => x.questionnaire_id,
                        principalTable: "questionnaires",
                        principalColumn: "questionnaire_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "macro_criterion_question_options",
                columns: table => new
                {
                    macro_criterion_question_option_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    macro_criterion_question_id = table.Column<long>(type: "bigint", nullable: false),
                    equivalence_scale_id = table.Column<int>(type: "integer", nullable: false),
                    option_order = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_macro_criterion_question_option_id", x => x.macro_criterion_question_option_id);
                    table.CheckConstraint("ck_macro_criterion_question_options_option_order", "option_order between 1 and 5");
                    table.ForeignKey(
                        name: "fk_macro_criterion_question_options_equivalence_scale_id",
                        column: x => x.equivalence_scale_id,
                        principalTable: "equivalence_scales",
                        principalColumn: "equivalence_scale_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_macro_criterion_question_options_macro_criterion_question_id",
                        column: x => x.macro_criterion_question_id,
                        principalTable: "macro_criterion_questions",
                        principalColumn: "macro_criterion_question_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "qualitative_analysis_details",
                columns: table => new
                {
                    qualitative_analysis_detail_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    qualitative_analysis_id = table.Column<int>(type: "integer", nullable: false),
                    macro_criterion_question_id = table.Column<long>(type: "bigint", nullable: false),
                    equivalence_scale_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_qualitative_analysis_detail_id", x => x.qualitative_analysis_detail_id);
                    table.ForeignKey(
                        name: "fk_qualitative_analysis_details_equivalence_scale_id",
                        column: x => x.equivalence_scale_id,
                        principalTable: "equivalence_scales",
                        principalColumn: "equivalence_scale_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_qualitative_analysis_details_macro_criterion_question_id",
                        column: x => x.macro_criterion_question_id,
                        principalTable: "macro_criterion_questions",
                        principalColumn: "macro_criterion_question_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_qualitative_analysis_details_qualitative_analysis_id",
                        column: x => x.qualitative_analysis_id,
                        principalTable: "qualitative_analyses",
                        principalColumn: "qualitative_analysis_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "qualitative_evaluation_details",
                columns: table => new
                {
                    qualitative_evaluation_detail_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    qualitative_evaluation_id = table.Column<int>(type: "integer", nullable: false),
                    qualitative_analysis_id = table.Column<int>(type: "integer", nullable: false),
                    rating = table.Column<double>(type: "double precision", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_qualitative_evaluation_detail_id", x => x.qualitative_evaluation_detail_id);
                    table.ForeignKey(
                        name: "fk_qualitative_evaluation_details_qualitative_analysis_id",
                        column: x => x.qualitative_analysis_id,
                        principalTable: "qualitative_analyses",
                        principalColumn: "qualitative_analysis_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_qualitative_evaluation_details_qualitative_evaluation_id",
                        column: x => x.qualitative_evaluation_id,
                        principalTable: "qualitative_evaluations",
                        principalColumn: "qualitative_evaluation_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_macro_criterion_question_options_equivalence_scale_id",
                table: "macro_criterion_question_options",
                column: "equivalence_scale_id");

            migrationBuilder.CreateIndex(
                name: "ux_macro_criterion_question_options_question_order",
                table: "macro_criterion_question_options",
                columns: new[] { "macro_criterion_question_id", "option_order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_macro_criterion_question_options_question_scale",
                table: "macro_criterion_question_options",
                columns: new[] { "macro_criterion_question_id", "equivalence_scale_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_macro_criterion_questions_consulted_source_id",
                table: "macro_criterion_questions",
                column: "consulted_source_id");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_analyses_macro_criterion_id",
                table: "qualitative_analyses",
                column: "macro_criterion_id");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_analyses_questionnaire_id",
                table: "qualitative_analyses",
                column: "questionnaire_id");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_analysis_details_equivalence_scale_id",
                table: "qualitative_analysis_details",
                column: "equivalence_scale_id");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_analysis_details_macro_criterion_question_id",
                table: "qualitative_analysis_details",
                column: "macro_criterion_question_id");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_analysis_details_qualitative_analysis_id",
                table: "qualitative_analysis_details",
                column: "qualitative_analysis_id");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_evaluation_details_qualitative_analysis_id",
                table: "qualitative_evaluation_details",
                column: "qualitative_analysis_id");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_evaluation_details_qualitative_evaluation_id",
                table: "qualitative_evaluation_details",
                column: "qualitative_evaluation_id");

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_evaluations_customer_id",
                table: "qualitative_evaluations",
                column: "customer_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "macro_criterion_question_options");

            migrationBuilder.DropTable(
                name: "qualitative_analysis_details");

            migrationBuilder.DropTable(
                name: "qualitative_evaluation_details");

            migrationBuilder.DropTable(
                name: "equivalence_scales");

            migrationBuilder.DropTable(
                name: "macro_criterion_questions");

            migrationBuilder.DropTable(
                name: "qualitative_analyses");

            migrationBuilder.DropTable(
                name: "qualitative_evaluations");

            migrationBuilder.DropTable(
                name: "consulted_sources");

            migrationBuilder.DropTable(
                name: "macro_criteria");

            migrationBuilder.DropTable(
                name: "questionnaires");
        }
    }
}
