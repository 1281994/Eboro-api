using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class make_birth_date_nullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Profession",
                table: "customers",
                newName: "profession");

            migrationBuilder.RenameColumn(
                name: "Nationality",
                table: "customers",
                newName: "nationality");

            migrationBuilder.RenameColumn(
                name: "Age",
                table: "customers",
                newName: "age");

            migrationBuilder.RenameColumn(
                name: "PersonType",
                table: "customers",
                newName: "person_type");

            migrationBuilder.RenameColumn(
                name: "MaritalStatusId",
                table: "customers",
                newName: "marital_status_id");

            migrationBuilder.RenameColumn(
                name: "IssueDate",
                table: "customers",
                newName: "issue_date");

            migrationBuilder.RenameColumn(
                name: "ExpirationDate",
                table: "customers",
                newName: "expiration_date");

            migrationBuilder.RenameColumn(
                name: "DocumentType",
                table: "customers",
                newName: "document_type");

            migrationBuilder.RenameColumn(
                name: "CustomerClassificationId",
                table: "customers",
                newName: "customer_classification_id");

            migrationBuilder.RenameColumn(
                name: "BranchId",
                table: "customers",
                newName: "branch_id");

            migrationBuilder.RenameColumn(
                name: "BirthDate",
                table: "customers",
                newName: "birth_date");

            migrationBuilder.RenameColumn(
                name: "AreaId",
                table: "customers",
                newName: "area_id");

            migrationBuilder.RenameIndex(
                name: "IX_customers_MaritalStatusId",
                table: "customers",
                newName: "IX_customers_marital_status_id");

            migrationBuilder.RenameIndex(
                name: "IX_customers_CustomerClassificationId",
                table: "customers",
                newName: "IX_customers_customer_classification_id");

            migrationBuilder.RenameIndex(
                name: "IX_customers_BranchId",
                table: "customers",
                newName: "IX_customers_branch_id");

            migrationBuilder.RenameIndex(
                name: "IX_customers_AreaId",
                table: "customers",
                newName: "IX_customers_area_id");

            migrationBuilder.AlterColumn<DateTime>(
                name: "birth_date",
                table: "customers",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "profession",
                table: "customers",
                newName: "Profession");

            migrationBuilder.RenameColumn(
                name: "nationality",
                table: "customers",
                newName: "Nationality");

            migrationBuilder.RenameColumn(
                name: "age",
                table: "customers",
                newName: "Age");

            migrationBuilder.RenameColumn(
                name: "person_type",
                table: "customers",
                newName: "PersonType");

            migrationBuilder.RenameColumn(
                name: "marital_status_id",
                table: "customers",
                newName: "MaritalStatusId");

            migrationBuilder.RenameColumn(
                name: "issue_date",
                table: "customers",
                newName: "IssueDate");

            migrationBuilder.RenameColumn(
                name: "expiration_date",
                table: "customers",
                newName: "ExpirationDate");

            migrationBuilder.RenameColumn(
                name: "document_type",
                table: "customers",
                newName: "DocumentType");

            migrationBuilder.RenameColumn(
                name: "customer_classification_id",
                table: "customers",
                newName: "CustomerClassificationId");

            migrationBuilder.RenameColumn(
                name: "branch_id",
                table: "customers",
                newName: "BranchId");

            migrationBuilder.RenameColumn(
                name: "birth_date",
                table: "customers",
                newName: "BirthDate");

            migrationBuilder.RenameColumn(
                name: "area_id",
                table: "customers",
                newName: "AreaId");

            migrationBuilder.RenameIndex(
                name: "IX_customers_marital_status_id",
                table: "customers",
                newName: "IX_customers_MaritalStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_customers_customer_classification_id",
                table: "customers",
                newName: "IX_customers_CustomerClassificationId");

            migrationBuilder.RenameIndex(
                name: "IX_customers_branch_id",
                table: "customers",
                newName: "IX_customers_BranchId");

            migrationBuilder.RenameIndex(
                name: "IX_customers_area_id",
                table: "customers",
                newName: "IX_customers_AreaId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "BirthDate",
                table: "customers",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }
    }
}
