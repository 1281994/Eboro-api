using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eboro_api.Models
{
    /// <inheritdoc />
    public partial class Remove_intermediate_tables_from_qualitative_evaluation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_qualitative_analysis_details_equivalence_scale_id",
                table: "qualitative_analysis_details");

            migrationBuilder.DropForeignKey(
                name: "fk_qualitative_analysis_details_macro_criterion_question_id",
                table: "qualitative_analysis_details");

            migrationBuilder.DropTable(
                name: "macro_criterion_question_assignments");

            migrationBuilder.DropTable(
                name: "macro_criterion_question_options");

            migrationBuilder.DropTable(
                name: "equivalence_scales");

            migrationBuilder.DropTable(
                name: "macro_criterion_questions");

            migrationBuilder.CreateTable(
                name: "questions",
                columns: table => new
                {
                    question_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    consulted_source_id = table.Column<int>(type: "integer", nullable: false),
                    number = table.Column<int>(type: "integer", nullable: false),
                    question = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    level = table.Column<short>(type: "smallint", nullable: false),
                    macro_criterion_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_question_id", x => x.question_id);
                    table.ForeignKey(
                        name: "fk_questions_consulted_source_id",
                        column: x => x.consulted_source_id,
                        principalTable: "consulted_sources",
                        principalColumn: "consulted_source_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_questions_macro_criterion_id",
                        column: x => x.macro_criterion_id,
                        principalTable: "macro_criteria",
                        principalColumn: "macro_criterion_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "answers",
                columns: table => new
                {
                    answer_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    legend = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    numeric_value = table.Column<short>(type: "smallint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false),
                    question_id = table.Column<long>(type: "bigint", nullable: false),
                    option_order = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_answer_id", x => x.answer_id);
                    table.ForeignKey(
                        name: "fk_answers_question_id",
                        column: x => x.question_id,
                        principalTable: "questions",
                        principalColumn: "question_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_answers_question_id",
                table: "answers",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "IX_questions_consulted_source_id",
                table: "questions",
                column: "consulted_source_id");

            migrationBuilder.CreateIndex(
                name: "IX_questions_macro_criterion_id",
                table: "questions",
                column: "macro_criterion_id");

            migrationBuilder.AddForeignKey(
                name: "fk_qualitative_analysis_details_equivalence_scale_id",
                table: "qualitative_analysis_details",
                column: "equivalence_scale_id",
                principalTable: "answers",
                principalColumn: "answer_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_qualitative_analysis_details_macro_criterion_question_id",
                table: "qualitative_analysis_details",
                column: "macro_criterion_question_id",
                principalTable: "questions",
                principalColumn: "question_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_qualitative_analysis_details_equivalence_scale_id",
                table: "qualitative_analysis_details");

            migrationBuilder.DropForeignKey(
                name: "fk_qualitative_analysis_details_macro_criterion_question_id",
                table: "qualitative_analysis_details");

            migrationBuilder.DropTable(
                name: "answers");

            migrationBuilder.DropTable(
                name: "questions");

            migrationBuilder.CreateTable(
                name: "equivalence_scales",
                columns: table => new
                {
                    equivalence_scale_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    legend = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    numeric_value = table.Column<short>(type: "smallint", nullable: false),
                    status = table.Column<bool>(type: "boolean", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_equivalence_scale_id", x => x.equivalence_scale_id);
                });

            migrationBuilder.CreateTable(
                name: "macro_criterion_questions",
                columns: table => new
                {
                    macro_criterion_question_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    consulted_source_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true, defaultValueSql: "now()"),
                    level = table.Column<short>(type: "smallint", nullable: false),
                    number = table.Column<int>(type: "integer", nullable: false),
                    question = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    status = table.Column<bool>(type: "boolean", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true)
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
                name: "macro_criterion_question_assignments",
                columns: table => new
                {
                    macro_criterion_question_assignment_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    macro_criterion_id = table.Column<int>(type: "integer", nullable: false),
                    macro_criterion_question_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_macro_criterion_question_assignment_id", x => x.macro_criterion_question_assignment_id);
                    table.ForeignKey(
                        name: "fk_macro_criterion_question_assignments_macro_criterion_id",
                        column: x => x.macro_criterion_id,
                        principalTable: "macro_criteria",
                        principalColumn: "macro_criterion_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_macro_criterion_question_assignments_macro_criterion_question_id",
                        column: x => x.macro_criterion_question_id,
                        principalTable: "macro_criterion_questions",
                        principalColumn: "macro_criterion_question_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "macro_criterion_question_options",
                columns: table => new
                {
                    macro_criterion_question_option_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    equivalence_scale_id = table.Column<int>(type: "integer", nullable: false),
                    macro_criterion_question_id = table.Column<long>(type: "bigint", nullable: false),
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

            migrationBuilder.CreateIndex(
                name: "IX_macro_criterion_question_assignments_macro_criterion_id",
                table: "macro_criterion_question_assignments",
                column: "macro_criterion_id");

            migrationBuilder.CreateIndex(
                name: "ux_macro_criterion_question_assignments_question_id",
                table: "macro_criterion_question_assignments",
                column: "macro_criterion_question_id",
                unique: true);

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

            migrationBuilder.AddForeignKey(
                name: "fk_qualitative_analysis_details_equivalence_scale_id",
                table: "qualitative_analysis_details",
                column: "equivalence_scale_id",
                principalTable: "equivalence_scales",
                principalColumn: "equivalence_scale_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_qualitative_analysis_details_macro_criterion_question_id",
                table: "qualitative_analysis_details",
                column: "macro_criterion_question_id",
                principalTable: "macro_criterion_questions",
                principalColumn: "macro_criterion_question_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
