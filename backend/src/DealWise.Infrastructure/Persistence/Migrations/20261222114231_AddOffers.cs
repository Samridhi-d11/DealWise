using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace DealWise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOffers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "offers",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    merchant_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    title = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    kind = table.Column<short>(type: "smallint", nullable: false),
                    coupon_code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true),
                    bank_id = table.Column<long>(type: "bigint", nullable: true),
                    card_type = table.Column<short>(type: "smallint", nullable: true),
                    card_product_id = table.Column<long>(type: "bigint", nullable: true),
                    membership_plan_id = table.Column<long>(type: "bigint", nullable: true),
                    calculation = table.Column<short>(type: "smallint", nullable: false),
                    discount_value = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    minimum_order = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    maximum_discount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    valid_from = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    valid_until = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    source_url = table.Column<string>(type: "varchar(2048)", maxLength: 2048, nullable: false),
                    verified_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_offers", x => x.id);
                    table.CheckConstraint("ck_offers_discount", "discount_value > 0 AND (calculation = 2 OR (calculation = 1 AND discount_value <= 100))");
                    table.CheckConstraint("ck_offers_kind", "(kind = 1 AND bank_id IS NULL AND card_type IS NULL AND card_product_id IS NULL) OR (kind IN (2, 3) AND bank_id IS NOT NULL AND coupon_code IS NULL)");
                    table.CheckConstraint("ck_offers_limits", "COALESCE(minimum_order, 1) > 0 AND COALESCE(maximum_discount, 1) > 0");
                    table.CheckConstraint("ck_offers_required", "TRIM(code) <> '' AND TRIM(title) <> '' AND source_url LIKE 'https://%'");
                    table.CheckConstraint("ck_offers_window", "valid_until IS NULL OR valid_until > valid_from");
                    table.ForeignKey(
                        name: "fk_offers_banks_bank_id",
                        column: x => x.bank_id,
                        principalTable: "banks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_offers_card_products_card_product_id",
                        column: x => x.card_product_id,
                        principalTable: "card_products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_offers_membership_plans_membership_plan_id",
                        column: x => x.membership_plan_id,
                        principalTable: "membership_plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_offers_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "voucher_offers",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    merchant_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    seller = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false),
                    discount_percent = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    denomination = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    maximum_face_value = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    allows_coupons = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    valid_from = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    valid_until = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    source_url = table.Column<string>(type: "varchar(2048)", maxLength: 2048, nullable: false),
                    verified_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_voucher_offers", x => x.id);
                    table.CheckConstraint("ck_voucher_offers_required", "TRIM(code) <> '' AND TRIM(seller) <> '' AND source_url LIKE 'https://%'");
                    table.CheckConstraint("ck_voucher_offers_value", "discount_percent > 0 AND discount_percent < 100 AND denomination > 0 AND maximum_face_value >= denomination");
                    table.CheckConstraint("ck_voucher_offers_window", "valid_until IS NULL OR valid_until > valid_from");
                    table.ForeignKey(
                        name: "fk_voucher_offers_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "offer_products",
                columns: table => new
                {
                    offer_id = table.Column<long>(type: "bigint", nullable: false),
                    product_id = table.Column<long>(type: "bigint", nullable: false),
                    is_excluded = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_offer_products", x => new { x.offer_id, x.product_id });
                    table.ForeignKey(
                        name: "fk_offer_products_offers_offer_id",
                        column: x => x.offer_id,
                        principalTable: "offers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_offer_products_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "offer_stacking_rules",
                columns: table => new
                {
                    offer_id = table.Column<long>(type: "bigint", nullable: false),
                    other_offer_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_offer_stacking_rules", x => new { x.offer_id, x.other_offer_id });
                    table.ForeignKey(
                        name: "fk_offer_stacking_rules_offers_offer_id",
                        column: x => x.offer_id,
                        principalTable: "offers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_offer_stacking_rules_offers_other_offer_id",
                        column: x => x.other_offer_id,
                        principalTable: "offers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_offer_products_product_id",
                table: "offer_products",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_offer_stacking_rules_other_offer_id",
                table: "offer_stacking_rules",
                column: "other_offer_id");

            migrationBuilder.CreateIndex(
                name: "ix_offers_bank_id",
                table: "offers",
                column: "bank_id");

            migrationBuilder.CreateIndex(
                name: "ix_offers_card_product_id",
                table: "offers",
                column: "card_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_offers_membership_plan_id",
                table: "offers",
                column: "membership_plan_id");

            migrationBuilder.CreateIndex(
                name: "ix_offers_merchant_id_valid_from",
                table: "offers",
                columns: new[] { "merchant_id", "valid_from" });

            migrationBuilder.CreateIndex(
                name: "uq_offers_code_valid_from",
                table: "offers",
                columns: new[] { "code", "valid_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_voucher_offers_merchant_id_valid_from",
                table: "voucher_offers",
                columns: new[] { "merchant_id", "valid_from" });

            migrationBuilder.CreateIndex(
                name: "uq_voucher_offers_code_valid_from",
                table: "voucher_offers",
                columns: new[] { "code", "valid_from" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "offer_products");

            migrationBuilder.DropTable(
                name: "offer_stacking_rules");

            migrationBuilder.DropTable(
                name: "voucher_offers");

            migrationBuilder.DropTable(
                name: "offers");
        }
    }
}
