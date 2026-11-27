using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMacroCriterionQuestionAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_macro_criterion_question_assignments_macro_criterion_id",
                table: "macro_criterion_question_assignments",
                column: "macro_criterion_id");

            migrationBuilder.CreateIndex(
                name: "ux_macro_criterion_question_assignments_question_id",
                table: "macro_criterion_question_assignments",
                column: "macro_criterion_question_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "macro_criterion_question_assignments");
        }
    }
}
