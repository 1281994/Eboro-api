using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SharedData.Migrations
{
    /// <inheritdoc />
    public partial class AddWaypointHistorySeq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "dateVisit",
                table: "prospects",
                type: "timestamp(6) with time zone",
                precision: 6,
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(6) with time zone",
                oldPrecision: 6);

            migrationBuilder.AlterColumn<string>(
                name: "bussines_type",
                table: "prospects",
                type: "text",
                precision: 6,
                scale: 4,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldPrecision: 6,
                oldScale: 4);

            // Create sequence if not exists for waypoint_history_id
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM pg_class WHERE relkind = 'S' AND relname = 'customer_visit_history_waypoint_history_id_seq') THEN
                        CREATE SEQUENCE customer_visit_history_waypoint_history_id_seq START WITH 1 INCREMENT BY 1 NO MINVALUE NO MAXVALUE CACHE 1;
                    END IF;
                END
                $$;");

            // Set sequence to at least the max existing waypoint_history_id
            migrationBuilder.Sql(@"
                SELECT setval('customer_visit_history_waypoint_history_id_seq', COALESCE((SELECT MAX(waypoint_history_id) FROM customer_visit_history), 0));
            ");

            migrationBuilder.AlterColumn<long>(
                name: "waypoint_history_id",
                table: "customer_visit_history",
                type: "bigint",
                nullable: false,
                defaultValueSql: "nextval('customer_visit_history_waypoint_history_id_seq'::regclass)",
                oldClrType: typeof(long),
                oldType: "bigint");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "dateVisit",
                table: "prospects",
                type: "timestamp(6) with time zone",
                precision: 6,
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp(6) with time zone",
                oldPrecision: 6,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "bussines_type",
                table: "prospects",
                type: "text",
                precision: 6,
                scale: 4,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldPrecision: 6,
                oldScale: 4,
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "waypoint_history_id",
                table: "customer_visit_history",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldDefaultValueSql: "nextval('customer_visit_history_waypoint_history_id_seq'::regclass)");

            // Drop sequence if exists
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM pg_class WHERE relkind = 'S' AND relname = 'customer_visit_history_waypoint_history_id_seq') THEN
                        DROP SEQUENCE customer_visit_history_waypoint_history_id_seq;
                    END IF;
                END
                $$;");
        }
    }
}
