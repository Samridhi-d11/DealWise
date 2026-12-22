using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace DealWise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMemberships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "merchants",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false),
                    website_url = table.Column<string>(type: "varchar(2048)", maxLength: 2048, nullable: false),
                    is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchants", x => x.id);
                    table.CheckConstraint("ck_merchants_active", "is_active IN (0, 1)");
                    table.CheckConstraint("ck_merchants_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "membership_plans",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    merchant_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false),
                    is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_membership_plans", x => x.id);
                    table.CheckConstraint("ck_membership_plans_active", "is_active IN (0, 1)");
                    table.CheckConstraint("ck_membership_plans_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
                    table.ForeignKey(
                        name: "fk_membership_plans_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user_memberships",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    membership_plan_id = table.Column<long>(type: "bigint", nullable: false),
                    expires_on = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_memberships", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_memberships_membership_plans_membership_plan_id",
                        column: x => x.membership_plan_id,
                        principalTable: "membership_plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_memberships_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "uq_membership_plans_merchant_id_code",
                table: "membership_plans",
                columns: new[] { "merchant_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_merchants_code",
                table: "merchants",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_memberships_membership_plan_id",
                table: "user_memberships",
                column: "membership_plan_id");

            migrationBuilder.CreateIndex(
                name: "uq_user_memberships_user_id_membership_plan_id",
                table: "user_memberships",
                columns: new[] { "user_id", "membership_plan_id" },
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO merchants (id, code, name, website_url, is_active, created_at) VALUES
                    (1, 'AMAZON', 'Amazon', 'https://www.amazon.in/', 1, UTC_TIMESTAMP(6)),
                    (2, 'FLIPKART', 'Flipkart', 'https://www.flipkart.com/', 1, UTC_TIMESTAMP(6)),
                    (3, 'MYNTRA', 'Myntra', 'https://www.myntra.com/', 1, UTC_TIMESTAMP(6)),
                    (4, 'NYKAA', 'Nykaa', 'https://www.nykaa.com/', 1, UTC_TIMESTAMP(6)),
                    (5, 'TATA_NEU', 'Tata Neu', 'https://www.tataneu.com/', 1, UTC_TIMESTAMP(6)),
                    (6, 'BIGBASKET', 'BigBasket', 'https://www.bigbasket.com/', 1, UTC_TIMESTAMP(6)),
                    (7, 'SWIGGY', 'Swiggy', 'https://www.swiggy.com/', 1, UTC_TIMESTAMP(6));
                """);
            migrationBuilder.Sql("""
                INSERT INTO membership_plans (merchant_id, code, name, is_active, created_at) VALUES
                    (1, 'PRIME', 'Prime', 1, UTC_TIMESTAMP(6)),
                    (2, 'PLUS', 'Plus', 1, UTC_TIMESTAMP(6)),
                    (2, 'BLACK', 'Black', 1, UTC_TIMESTAMP(6)),
                    (3, 'INSIDER', 'Insider', 1, UTC_TIMESTAMP(6)),
                    (4, 'PRIVE', 'Privé', 1, UTC_TIMESTAMP(6)),
                    (5, 'NEUPASS', 'NeuPass', 1, UTC_TIMESTAMP(6)),
                    (6, 'BBSTAR', 'bbStar', 1, UTC_TIMESTAMP(6)),
                    (7, 'ONE', 'One', 1, UTC_TIMESTAMP(6));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_memberships");

            migrationBuilder.DropTable(
                name: "membership_plans");

            migrationBuilder.DropTable(
                name: "merchants");
        }
    }
}
