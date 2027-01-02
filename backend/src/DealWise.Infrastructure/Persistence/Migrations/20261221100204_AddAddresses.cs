using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace DealWise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAddresses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "postal_offices",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    external_office_id = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    postal_code = table.Column<string>(type: "char(6)", nullable: false),
                    office_name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    office_type = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true),
                    locality = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    city = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    district = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    state = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    source = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    imported_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_postal_offices", x => x.id);
                    table.CheckConstraint("ck_postal_offices_pin", "postal_code REGEXP '^[1-9][0-9]{5}$'");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user_addresses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    public_id = table.Column<byte[]>(type: "binary(16)", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    address_type = table.Column<short>(type: "smallint", nullable: false),
                    custom_label = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    address_line_1 = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    address_line_2 = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    address_line_3 = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    address_line_4 = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    city = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    district = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    state = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    postal_code = table.Column<string>(type: "char(6)", nullable: false),
                    is_default = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    default_owner_id = table.Column<long>(type: "bigint", nullable: true, computedColumnSql: "CASE WHEN is_default = 1 THEN user_id ELSE NULL END", stored: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_addresses", x => x.id);
                    table.CheckConstraint("ck_user_addresses_default", "is_default IN (0, 1)");
                    table.CheckConstraint("ck_user_addresses_pin", "postal_code REGEXP '^[1-9][0-9]{5}$'");
                    table.CheckConstraint("ck_user_addresses_required", "TRIM(address_line_1) <> '' AND TRIM(city) <> '' AND TRIM(state) <> ''");
                    table.CheckConstraint("ck_user_addresses_type", "address_type IN (1, 2, 3)");
                    table.ForeignKey(
                        name: "fk_user_addresses_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_postal_offices_postal_code",
                table: "postal_offices",
                column: "postal_code");

            migrationBuilder.CreateIndex(
                name: "uq_postal_offices_source_external_office_id",
                table: "postal_offices",
                columns: new[] { "source", "external_office_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_addresses_user_id",
                table: "user_addresses",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "uq_user_addresses_default_owner_id",
                table: "user_addresses",
                column: "default_owner_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_user_addresses_public_id",
                table: "user_addresses",
                column: "public_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "postal_offices");

            migrationBuilder.DropTable(
                name: "user_addresses");
        }
    }
}
