using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace DealWise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddListingRatings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "listing_ratings",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    merchant_listing_id = table.Column<long>(type: "bigint", nullable: false),
                    provider = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false),
                    rating_value = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    rating_count = table.Column<int>(type: "int", nullable: false),
                    observed_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_listing_ratings", x => x.id);
                    table.CheckConstraint("ck_listing_ratings_count", "rating_count > 0");
                    table.CheckConstraint("ck_listing_ratings_value", "rating_value > 0 AND rating_value <= 5");
                    table.ForeignKey(
                        name: "fk_listing_ratings_merchant_listings_merchant_listing_id",
                        column: x => x.merchant_listing_id,
                        principalTable: "merchant_listings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "uq_listing_ratings_merchant_listing_id",
                table: "listing_ratings",
                column: "merchant_listing_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "listing_ratings");
        }
    }
}
