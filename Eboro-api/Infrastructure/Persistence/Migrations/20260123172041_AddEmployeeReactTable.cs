using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeReactTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<short>(
                name: "state",
                table: "role_permissions",
                type: "smallint",
                nullable: false,
                oldClrType: typeof(short),
                oldType: "smallint",
                oldDefaultValue: (short)1);

            migrationBuilder.CreateTable(
                name: "employee_react",
                columns: table => new
                {
                    react_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employee_id_current = table.Column<int>(type: "integer", nullable: false),
                    employee_id_new = table.Column<int>(type: "integer", nullable: false),
                    date_react = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false),
                    reason = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    state = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employee_react_id", x => x.react_id);
                    table.ForeignKey(
                        name: "fk_employee_react_employee_id_current",
                        column: x => x.employee_id_current,
                        principalTable: "employees",
                        principalColumn: "employee_id");
                    table.ForeignKey(
                        name: "fk_employee_react_employee_id_new",
                        column: x => x.employee_id_new,
                        principalTable: "employees",
                        principalColumn: "employee_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_employee_react_employee_id_current",
                table: "employee_react",
                column: "employee_id_current");

            migrationBuilder.CreateIndex(
                name: "IX_employee_react_employee_id_new",
                table: "employee_react",
                column: "employee_id_new");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employee_react");

            migrationBuilder.AlterColumn<short>(
                name: "state",
                table: "role_permissions",
                type: "smallint",
                nullable: false,
                defaultValue: (short)1,
                oldClrType: typeof(short),
                oldType: "smallint");
        }
    }
}
