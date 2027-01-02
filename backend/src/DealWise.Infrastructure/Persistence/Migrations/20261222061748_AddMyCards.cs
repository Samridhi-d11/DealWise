using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace DealWise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMyCards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "banks",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false),
                    logo_url = table.Column<string>(type: "varchar(2048)", maxLength: 2048, nullable: true),
                    is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_banks", x => x.id);
                    table.CheckConstraint("ck_banks_active", "is_active IN (0, 1)");
                    table.CheckConstraint("ck_banks_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "card_networks",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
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
                    table.PrimaryKey("pk_card_networks", x => x.id);
                    table.CheckConstraint("ck_card_networks_active", "is_active IN (0, 1)");
                    table.CheckConstraint("ck_card_networks_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "card_products",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    bank_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false),
                    card_type = table.Column<short>(type: "smallint", nullable: false),
                    source_url = table.Column<string>(type: "varchar(2048)", maxLength: 2048, nullable: false),
                    observed_utc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_card_products", x => x.id);
                    table.CheckConstraint("ck_card_products_active", "is_active IN (0, 1)");
                    table.CheckConstraint("ck_card_products_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
                    table.CheckConstraint("ck_card_products_source", "TRIM(source_url) <> ''");
                    table.CheckConstraint("ck_card_products_type", "card_type IN (1, 2)");
                    table.ForeignKey(
                        name: "fk_card_products_banks_bank_id",
                        column: x => x.bank_id,
                        principalTable: "banks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "card_product_networks",
                columns: table => new
                {
                    card_product_id = table.Column<long>(type: "bigint", nullable: false),
                    card_network_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_card_product_networks", x => new { x.card_product_id, x.card_network_id });
                    table.ForeignKey(
                        name: "fk_card_product_networks_card_networks_card_network_id",
                        column: x => x.card_network_id,
                        principalTable: "card_networks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_card_product_networks_card_products_card_product_id",
                        column: x => x.card_product_id,
                        principalTable: "card_products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user_cards",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    card_product_id = table.Column<long>(type: "bigint", nullable: false),
                    card_network_id = table.Column<long>(type: "bigint", nullable: true),
                    nickname = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    public_id = table.Column<byte[]>(type: "binary(16)", nullable: false),
                    is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    network_key = table.Column<long>(type: "bigint", nullable: false, computedColumnSql: "COALESCE(card_network_id, 0)", stored: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_cards", x => x.id);
                    table.CheckConstraint("ck_user_cards_active", "is_active IN (0, 1)");
                    table.ForeignKey(
                        name: "fk_user_cards_card_product_networks_card_product_id",
                        columns: x => new { x.card_product_id, x.card_network_id },
                        principalTable: "card_product_networks",
                        principalColumns: new[] { "card_product_id", "card_network_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_cards_card_products_card_product_id",
                        column: x => x.card_product_id,
                        principalTable: "card_products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_cards_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "uq_banks_code",
                table: "banks",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_card_networks_code",
                table: "card_networks",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_card_product_networks_card_network_id",
                table: "card_product_networks",
                column: "card_network_id");

            migrationBuilder.CreateIndex(
                name: "uq_card_products_bank_id_code",
                table: "card_products",
                columns: new[] { "bank_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_cards_card_product_id_card_network_id",
                table: "user_cards",
                columns: new[] { "card_product_id", "card_network_id" });

            migrationBuilder.CreateIndex(
                name: "uq_user_cards_public_id",
                table: "user_cards",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_user_cards_user_id_card_product_id_network_key",
                table: "user_cards",
                columns: new[] { "user_id", "card_product_id", "network_key" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_cards");

            migrationBuilder.DropTable(
                name: "card_product_networks");

            migrationBuilder.DropTable(
                name: "card_networks");

            migrationBuilder.DropTable(
                name: "card_products");

            migrationBuilder.DropTable(
                name: "banks");
        }
    }
}
