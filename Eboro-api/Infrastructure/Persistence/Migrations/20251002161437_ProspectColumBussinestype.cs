using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SharedData.Migrations
{
    /// <inheritdoc />
    public partial class ProspectColumBussinestype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                 name: "bussines_type",
                 table: "prospects",
                 type: "text",
                 nullable: false,
                 defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bussines_type",
                table: "prospects");
        }
    }
}
