using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace DealWise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductListings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "merchant_domains",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    merchant_id = table.Column<long>(type: "bigint", nullable: false),
                    hostname = table.Column<string>(type: "varchar(253)", maxLength: 253, nullable: false),
                    path_prefix = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchant_domains", x => x.id);
                    table.CheckConstraint("ck_merchant_domains_host", "TRIM(hostname) <> '' AND hostname = LOWER(hostname)");
                    table.CheckConstraint("ck_merchant_domains_path", "path_prefix LIKE '/%'");
                    table.ForeignKey(
                        name: "fk_merchant_domains_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    public_id = table.Column<byte[]>(type: "binary(16)", nullable: false),
                    product_key = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_products", x => x.id);
                    table.CheckConstraint("ck_products_required", "TRIM(product_key) <> '' AND TRIM(name) <> ''");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "product_variants",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    public_id = table.Column<byte[]>(type: "binary(16)", nullable: false),
                    product_id = table.Column<long>(type: "bigint", nullable: false),
                    variant_key = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    label = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_variants", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_variants_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "merchant_listings",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    merchant_id = table.Column<long>(type: "bigint", nullable: false),
                    product_variant_id = table.Column<long>(type: "bigint", nullable: false),
                    external_id = table.Column<string>(type: "varchar(400)", maxLength: 400, nullable: false, collation: "utf8mb4_bin"),
                    product_url = table.Column<string>(type: "varchar(2048)", maxLength: 2048, nullable: false),
                    title = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchant_listings", x => x.id);
                    table.CheckConstraint("ck_merchant_listings_url", "product_url LIKE 'https://%'");
                    table.ForeignKey(
                        name: "fk_merchant_listings_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_merchant_listings_product_variants_product_variant_id",
                        column: x => x.product_variant_id,
                        principalTable: "product_variants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "listing_price_observations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    merchant_listing_id = table.Column<long>(type: "bigint", nullable: false),
                    provider = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false),
                    listed_price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    delivery_charge = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    availability = table.Column<short>(type: "smallint", nullable: false),
                    observed_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_listing_price_observations", x => x.id);
                    table.CheckConstraint("ck_listing_price_observations_delivery", "delivery_charge IS NULL OR delivery_charge >= 0");
                    table.CheckConstraint("ck_listing_price_observations_price", "listed_price > 0");
                    table.CheckConstraint("ck_listing_price_observations_stock", "availability BETWEEN 0 AND 2");
                    table.ForeignKey(
                        name: "fk_listing_price_observations_merchant_listing_id",
                        column: x => x.merchant_listing_id,
                        principalTable: "merchant_listings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_listing_price_observations_merchant_listing_id_observed_at",
                table: "listing_price_observations",
                columns: new[] { "merchant_listing_id", "observed_at" });

            migrationBuilder.CreateIndex(
                name: "ix_merchant_domains_merchant_id",
                table: "merchant_domains",
                column: "merchant_id");

            migrationBuilder.CreateIndex(
                name: "uq_merchant_domains_hostname",
                table: "merchant_domains",
                column: "hostname",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_merchant_listings_product_variant_id",
                table: "merchant_listings",
                column: "product_variant_id");

            migrationBuilder.CreateIndex(
                name: "uq_merchant_listings_merchant_id_external_id",
                table: "merchant_listings",
                columns: new[] { "merchant_id", "external_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_product_variants_product_id_variant_key",
                table: "product_variants",
                columns: new[] { "product_id", "variant_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_product_variants_public_id",
                table: "product_variants",
                column: "public_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_products_product_key",
                table: "products",
                column: "product_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_products_public_id",
                table: "products",
                column: "public_id",
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO merchants (code, name, website_url, is_active, created_at) VALUES
                    ('CROMA', 'Croma', 'https://www.croma.com/', 1, UTC_TIMESTAMP(6)),
                    ('RELIANCE_DIGITAL', 'Reliance Digital', 'https://www.reliancedigital.in/', 1, UTC_TIMESTAMP(6)),
                    ('VIJAY_SALES', 'Vijay Sales', 'https://www.vijaysales.com/', 1, UTC_TIMESTAMP(6)),
                    ('TATA_CLIQ', 'Tata CLiQ', 'https://www.tatacliq.com/', 1, UTC_TIMESTAMP(6)),
                    ('SAMSUNG', 'Samsung', 'https://www.samsung.com/in/', 1, UTC_TIMESTAMP(6));
                """);
            migrationBuilder.Sql("""
                INSERT INTO merchant_domains (merchant_id, hostname, path_prefix)
                SELECT m.id, d.hostname, d.path_prefix FROM merchants m JOIN (
                    SELECT 'AMAZON' AS code, 'amazon.in' AS hostname, '/' AS path_prefix
                    UNION ALL SELECT 'FLIPKART', 'flipkart.com', '/'
                    UNION ALL SELECT 'MYNTRA', 'myntra.com', '/'
                    UNION ALL SELECT 'NYKAA', 'nykaa.com', '/'
                    UNION ALL SELECT 'CROMA', 'croma.com', '/'
                    UNION ALL SELECT 'RELIANCE_DIGITAL', 'reliancedigital.in', '/'
                    UNION ALL SELECT 'VIJAY_SALES', 'vijaysales.com', '/'
                    UNION ALL SELECT 'TATA_CLIQ', 'tatacliq.com', '/'
                    UNION ALL SELECT 'SAMSUNG', 'samsung.com', '/in/'
                ) d ON d.code = m.code;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "listing_price_observations");

            migrationBuilder.DropTable(
                name: "merchant_domains");

            migrationBuilder.DropTable(
                name: "merchant_listings");

            migrationBuilder.DropTable(
                name: "product_variants");

            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.Sql(
                "DELETE FROM merchants WHERE code IN ('CROMA', 'RELIANCE_DIGITAL', 'VIJAY_SALES', 'TATA_CLIQ', 'SAMSUNG')");
        }
    }
}
