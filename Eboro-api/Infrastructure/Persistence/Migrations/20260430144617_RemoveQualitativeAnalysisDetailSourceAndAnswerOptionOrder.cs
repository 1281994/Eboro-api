using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveQualitativeAnalysisDetailSourceAndAnswerOptionOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_qualitative_analysis_details_consulted_source_id",
                table: "qualitative_analysis_details");

            migrationBuilder.DropIndex(
                name: "IX_qualitative_analysis_details_consulted_source_id",
                table: "qualitative_analysis_details");

            migrationBuilder.DropColumn(
                name: "consulted_source_id",
                table: "qualitative_analysis_details");

            migrationBuilder.DropColumn(
                name: "option_order",
                table: "answers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "consulted_source_id",
                table: "qualitative_analysis_details",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "option_order",
                table: "answers",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.CreateIndex(
                name: "IX_qualitative_analysis_details_consulted_source_id",
                table: "qualitative_analysis_details",
                column: "consulted_source_id");

            migrationBuilder.AddForeignKey(
                name: "fk_qualitative_analysis_details_consulted_source_id",
                table: "qualitative_analysis_details",
                column: "consulted_source_id",
                principalTable: "consulted_sources",
                principalColumn: "consulted_source_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
