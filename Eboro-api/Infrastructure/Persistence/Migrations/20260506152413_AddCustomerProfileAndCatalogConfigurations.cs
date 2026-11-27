using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eboro_api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerProfileAndCatalogConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<short>(
                name: "Age",
                table: "customers",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                table: "customers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "BirthDate",
                table: "customers",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "customers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CustomerClassificationId",
                table: "customers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DocumentType",
                table: "customers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "customers",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "IssueDate",
                table: "customers",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "MaritalStatusId",
                table: "customers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                table: "customers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonType",
                table: "customers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Profession",
                table: "customers",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "areas",
                columns: table => new
                {
                    area_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    area_code = table.Column<short>(type: "smallint", nullable: false),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    create_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    update_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_area_id", x => x.area_id);
                });

            migrationBuilder.CreateTable(
                name: "article_types",
                columns: table => new
                {
                    article_type_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    item_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_article_type_id", x => x.article_type_id);
                });

            migrationBuilder.CreateTable(
                name: "brands",
                columns: table => new
                {
                    brand_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    brand_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    comment = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_brand_id", x => x.brand_id);
                });

            migrationBuilder.CreateTable(
                name: "commerce_categories",
                columns: table => new
                {
                    commerce_category_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<int>(type: "integer", nullable: false),
                    category_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    note = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    create_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    update_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_commerce_category_id", x => x.commerce_category_id);
                });

            migrationBuilder.CreateTable(
                name: "customer_classifications",
                columns: table => new
                {
                    customer_classification_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    customer_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_classification_id", x => x.customer_classification_id);
                });

            migrationBuilder.CreateTable(
                name: "heritage_evaluations",
                columns: table => new
                {
                    heritage_evaluation_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    evaluation_number = table.Column<long>(type: "bigint", nullable: false),
                    evaluation_date = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false),
                    observation = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    total_assets = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    total_liabilities = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_heritage_evaluation_id", x => x.heritage_evaluation_id);
                });

            migrationBuilder.CreateTable(
                name: "income_frequencies",
                columns: table => new
                {
                    income_frequency_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    frequency = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_income_frequency_id", x => x.income_frequency_id);
                });

            migrationBuilder.CreateTable(
                name: "kinships",
                columns: table => new
                {
                    kinship_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    kinship_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_kinship_id", x => x.kinship_id);
                });

            migrationBuilder.CreateTable(
                name: "marital_statuses",
                columns: table => new
                {
                    marital_status_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    description = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_marital_status_id", x => x.marital_status_id);
                });

            migrationBuilder.CreateTable(
                name: "branches",
                columns: table => new
                {
                    branch_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    area_id = table.Column<int>(type: "integer", nullable: false),
                    code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    branch_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    description = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    address = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    opening_date = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false),
                    create_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    update_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_branch_id", x => x.branch_id);
                    table.ForeignKey(
                        name: "fk_branches_area_id",
                        column: x => x.area_id,
                        principalTable: "areas",
                        principalColumn: "area_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "list_assets",
                columns: table => new
                {
                    asset_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    brand_id = table.Column<int>(type: "integer", nullable: false),
                    article_type_id = table.Column<int>(type: "integer", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    model = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    serial_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    color = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    item_conditions = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    purchase_price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    availability = table.Column<bool>(type: "boolean", nullable: false),
                    observation = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    item_evidence_url = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_list_asset_id", x => x.asset_id);
                    table.ForeignKey(
                        name: "fk_list_assets_article_type_id",
                        column: x => x.article_type_id,
                        principalTable: "article_types",
                        principalColumn: "article_type_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_list_assets_brand_id",
                        column: x => x.brand_id,
                        principalTable: "brands",
                        principalColumn: "brand_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "customer_profiles",
                columns: table => new
                {
                    customer_profile_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    profile_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    date_created = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    approval_date = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    customer_signature = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    approval = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    customer_id = table.Column<int>(type: "integer", nullable: false),
                    employee_id = table.Column<int>(type: "integer", nullable: false),
                    income_frequency_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_profile_id", x => x.customer_profile_id);
                    table.ForeignKey(
                        name: "fk_customer_profiles_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "customer_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_customer_profiles_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "employee_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_customer_profiles_income_frequency_id",
                        column: x => x.income_frequency_id,
                        principalTable: "income_frequencies",
                        principalColumn: "income_frequency_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "personal_references",
                columns: table => new
                {
                    reference_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    customer_id = table.Column<int>(type: "integer", nullable: false),
                    kinship_id = table.Column<int>(type: "integer", nullable: false),
                    identity_card = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    fullname = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    time_friendship = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    phone = table.Column<List<string>>(type: "character varying[]", nullable: false),
                    address = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_personal_reference_id", x => x.reference_id);
                    table.ForeignKey(
                        name: "fk_personal_references_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "customer_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_personal_references_kinship_id",
                        column: x => x.kinship_id,
                        principalTable: "kinships",
                        principalColumn: "kinship_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "customer_items",
                columns: table => new
                {
                    customer_items_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    customer_id = table.Column<int>(type: "integer", nullable: false),
                    heritage_asset_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_items_id", x => x.customer_items_id);
                    table.ForeignKey(
                        name: "fk_customer_items_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "customer_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_customer_items_heritage_asset_id",
                        column: x => x.heritage_asset_id,
                        principalTable: "list_assets",
                        principalColumn: "asset_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "heritage_details",
                columns: table => new
                {
                    detail_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    evaluation_id = table.Column<int>(type: "integer", nullable: false),
                    asset_id = table.Column<int>(type: "integer", nullable: false),
                    estimated_value = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    amount_owed = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    net_asset_value = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_heritage_detail_id", x => x.detail_id);
                    table.ForeignKey(
                        name: "fk_heritage_details_asset_id",
                        column: x => x.asset_id,
                        principalTable: "list_assets",
                        principalColumn: "asset_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_heritage_details_evaluation_id",
                        column: x => x.evaluation_id,
                        principalTable: "heritage_evaluations",
                        principalColumn: "heritage_evaluation_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "warranties",
                columns: table => new
                {
                    warranties_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    asset_id = table.Column<int>(type: "integer", nullable: false),
                    guarantee_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    note = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_warranty_id", x => x.warranties_id);
                    table.ForeignKey(
                        name: "fk_warranties_asset_id",
                        column: x => x.asset_id,
                        principalTable: "list_assets",
                        principalColumn: "asset_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "economic_activities",
                columns: table => new
                {
                    economic_activity_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<int>(type: "integer", nullable: false),
                    activity_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    business_address = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    business_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    operating_time = table.Column<short>(type: "smallint", nullable: false),
                    employees_number = table.Column<short>(type: "smallint", nullable: true),
                    latitude = table.Column<decimal>(type: "numeric(10,6)", precision: 10, scale: 6, nullable: true),
                    longitude = table.Column<decimal>(type: "numeric(10,6)", precision: 10, scale: 6, nullable: true),
                    observation = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    create_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    update_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    commerce_category_id = table.Column<int>(type: "integer", nullable: false),
                    customer_profile_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_economic_activity_id", x => x.economic_activity_id);
                    table.ForeignKey(
                        name: "fk_economic_activities_commerce_category_id",
                        column: x => x.commerce_category_id,
                        principalTable: "commerce_categories",
                        principalColumn: "commerce_category_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_economic_activities_customer_profile_id",
                        column: x => x.customer_profile_id,
                        principalTable: "customer_profiles",
                        principalColumn: "customer_profile_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "final_beneficiaries",
                columns: table => new
                {
                    final_beneficiary_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    beneficiary_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    beneficiary_last_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    own_action = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    customer_profile_id = table.Column<int>(type: "integer", nullable: false),
                    kinship_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_final_beneficiary_id", x => x.final_beneficiary_id);
                    table.ForeignKey(
                        name: "fk_final_beneficiaries_customer_profile_id",
                        column: x => x.customer_profile_id,
                        principalTable: "customer_profiles",
                        principalColumn: "customer_profile_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_final_beneficiaries_kinship_id",
                        column: x => x.kinship_id,
                        principalTable: "kinships",
                        principalColumn: "kinship_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "source_incomes",
                columns: table => new
                {
                    source_income_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    secondary_source = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    monthly_income = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    other_incomes = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    total_income = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp(6) with time zone", precision: 6, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    customer_profile_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_source_income_id", x => x.source_income_id);
                    table.ForeignKey(
                        name: "fk_source_incomes_customer_profile_id",
                        column: x => x.customer_profile_id,
                        principalTable: "customer_profiles",
                        principalColumn: "customer_profile_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "transaction_profiles",
                columns: table => new
                {
                    transaction_profile_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    average_sales = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    operation_type = table.Column<short>(type: "smallint", nullable: false),
                    customer_profile_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transaction_profile_id", x => x.transaction_profile_id);
                    table.ForeignKey(
                        name: "fk_transaction_profiles_customer_profile_id",
                        column: x => x.customer_profile_id,
                        principalTable: "customer_profiles",
                        principalColumn: "customer_profile_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_customers_AreaId",
                table: "customers",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_customers_BranchId",
                table: "customers",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_customers_CustomerClassificationId",
                table: "customers",
                column: "CustomerClassificationId");

            migrationBuilder.CreateIndex(
                name: "IX_customers_MaritalStatusId",
                table: "customers",
                column: "MaritalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_branches_area_id",
                table: "branches",
                column: "area_id");

            migrationBuilder.CreateIndex(
                name: "IX_customer_items_customer_id",
                table: "customer_items",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_customer_items_heritage_asset_id",
                table: "customer_items",
                column: "heritage_asset_id");

            migrationBuilder.CreateIndex(
                name: "IX_customer_profiles_customer_id",
                table: "customer_profiles",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_customer_profiles_employee_id",
                table: "customer_profiles",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_customer_profiles_income_frequency_id",
                table: "customer_profiles",
                column: "income_frequency_id");

            migrationBuilder.CreateIndex(
                name: "IX_economic_activities_commerce_category_id",
                table: "economic_activities",
                column: "commerce_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_economic_activities_customer_profile_id",
                table: "economic_activities",
                column: "customer_profile_id");

            migrationBuilder.CreateIndex(
                name: "IX_final_beneficiaries_customer_profile_id",
                table: "final_beneficiaries",
                column: "customer_profile_id");

            migrationBuilder.CreateIndex(
                name: "IX_final_beneficiaries_kinship_id",
                table: "final_beneficiaries",
                column: "kinship_id");

            migrationBuilder.CreateIndex(
                name: "IX_heritage_details_asset_id",
                table: "heritage_details",
                column: "asset_id");

            migrationBuilder.CreateIndex(
                name: "IX_heritage_details_evaluation_id",
                table: "heritage_details",
                column: "evaluation_id");

            migrationBuilder.CreateIndex(
                name: "IX_list_assets_article_type_id",
                table: "list_assets",
                column: "article_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_list_assets_brand_id",
                table: "list_assets",
                column: "brand_id");

            migrationBuilder.CreateIndex(
                name: "IX_personal_references_customer_id",
                table: "personal_references",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_personal_references_kinship_id",
                table: "personal_references",
                column: "kinship_id");

            migrationBuilder.CreateIndex(
                name: "IX_source_incomes_customer_profile_id",
                table: "source_incomes",
                column: "customer_profile_id");

            migrationBuilder.CreateIndex(
                name: "IX_transaction_profiles_customer_profile_id",
                table: "transaction_profiles",
                column: "customer_profile_id");

            migrationBuilder.CreateIndex(
                name: "IX_warranties_asset_id",
                table: "warranties",
                column: "asset_id");

            migrationBuilder.AddForeignKey(
                name: "fk_customers_area_id",
                table: "customers",
                column: "AreaId",
                principalTable: "areas",
                principalColumn: "area_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_customers_branch_id",
                table: "customers",
                column: "BranchId",
                principalTable: "branches",
                principalColumn: "branch_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_customers_customer_classification_id",
                table: "customers",
                column: "CustomerClassificationId",
                principalTable: "customer_classifications",
                principalColumn: "customer_classification_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_customers_marital_status_id",
                table: "customers",
                column: "MaritalStatusId",
                principalTable: "marital_statuses",
                principalColumn: "marital_status_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_customers_area_id",
                table: "customers");

            migrationBuilder.DropForeignKey(
                name: "fk_customers_branch_id",
                table: "customers");

            migrationBuilder.DropForeignKey(
                name: "fk_customers_customer_classification_id",
                table: "customers");

            migrationBuilder.DropForeignKey(
                name: "fk_customers_marital_status_id",
                table: "customers");

            migrationBuilder.DropTable(
                name: "branches");

            migrationBuilder.DropTable(
                name: "customer_classifications");

            migrationBuilder.DropTable(
                name: "customer_items");

            migrationBuilder.DropTable(
                name: "economic_activities");

            migrationBuilder.DropTable(
                name: "final_beneficiaries");

            migrationBuilder.DropTable(
                name: "heritage_details");

            migrationBuilder.DropTable(
                name: "marital_statuses");

            migrationBuilder.DropTable(
                name: "personal_references");

            migrationBuilder.DropTable(
                name: "source_incomes");

            migrationBuilder.DropTable(
                name: "transaction_profiles");

            migrationBuilder.DropTable(
                name: "warranties");

            migrationBuilder.DropTable(
                name: "areas");

            migrationBuilder.DropTable(
                name: "commerce_categories");

            migrationBuilder.DropTable(
                name: "heritage_evaluations");

            migrationBuilder.DropTable(
                name: "kinships");

            migrationBuilder.DropTable(
                name: "customer_profiles");

            migrationBuilder.DropTable(
                name: "list_assets");

            migrationBuilder.DropTable(
                name: "income_frequencies");

            migrationBuilder.DropTable(
                name: "article_types");

            migrationBuilder.DropTable(
                name: "brands");

            migrationBuilder.DropIndex(
                name: "IX_customers_AreaId",
                table: "customers");

            migrationBuilder.DropIndex(
                name: "IX_customers_BranchId",
                table: "customers");

            migrationBuilder.DropIndex(
                name: "IX_customers_CustomerClassificationId",
                table: "customers");

            migrationBuilder.DropIndex(
                name: "IX_customers_MaritalStatusId",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "Age",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "AreaId",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "BirthDate",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "CustomerClassificationId",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "DocumentType",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "IssueDate",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "MaritalStatusId",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "Nationality",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "PersonType",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "Profession",
                table: "customers");
        }
    }
}
