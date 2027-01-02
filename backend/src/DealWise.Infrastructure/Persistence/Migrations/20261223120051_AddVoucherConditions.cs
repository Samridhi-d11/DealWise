using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DealWise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVoucherConditions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "bank_id",
                table: "voucher_offers",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "monthly_limit",
                table: "voucher_offers",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_voucher_offers_bank_id",
                table: "voucher_offers",
                column: "bank_id");

            migrationBuilder.AddCheckConstraint(
                name: "ck_voucher_offers_limit",
                table: "voucher_offers",
                sql: "monthly_limit IS NULL OR monthly_limit >= denomination");

            migrationBuilder.AddForeignKey(
                name: "fk_voucher_offers_banks_bank_id",
                table: "voucher_offers",
                column: "bank_id",
                principalTable: "banks",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_voucher_offers_banks_bank_id",
                table: "voucher_offers");

            migrationBuilder.DropIndex(
                name: "ix_voucher_offers_bank_id",
                table: "voucher_offers");

            migrationBuilder.DropCheckConstraint(
                name: "ck_voucher_offers_limit",
                table: "voucher_offers");

            migrationBuilder.DropColumn(
                name: "bank_id",
                table: "voucher_offers");

            migrationBuilder.DropColumn(
                name: "monthly_limit",
                table: "voucher_offers");
        }
    }
}
