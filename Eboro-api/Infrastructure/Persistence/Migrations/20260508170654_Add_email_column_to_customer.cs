using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Add_email_column_to_customer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "email",
                table: "customers",
                type: "character varying(128)",
                maxLength: 128,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "email",
                table: "customers");
        }
    }
}
