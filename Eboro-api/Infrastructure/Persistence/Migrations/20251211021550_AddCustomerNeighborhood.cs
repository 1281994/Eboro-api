using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SharedData.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerNeighborhood : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "neighborhood",
                table: "customers",
                type: "character varying(128)",
                maxLength: 128,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "neighborhood",
                table: "customers");
        }
    }
}
