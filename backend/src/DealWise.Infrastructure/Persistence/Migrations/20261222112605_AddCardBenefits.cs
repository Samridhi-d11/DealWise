using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace DealWise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCardBenefits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "reward_programs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    bank_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false),
                    inr_per_point = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    source_url = table.Column<string>(type: "varchar(2048)", maxLength: 2048, nullable: false),
                    verified_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    updated_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reward_programs", x => x.id);
                    table.CheckConstraint("ck_reward_programs_rate", "inr_per_point IS NULL OR inr_per_point > 0");
                    table.CheckConstraint("ck_reward_programs_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
                    table.ForeignKey(
                        name: "fk_reward_programs_banks_bank_id",
                        column: x => x.bank_id,
                        principalTable: "banks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "card_benefits",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    card_product_id = table.Column<long>(type: "bigint", nullable: false),
                    merchant_id = table.Column<long>(type: "bigint", nullable: true),
                    membership_plan_id = table.Column<long>(type: "bigint", nullable: true),
                    reward_program_id = table.Column<long>(type: "bigint", nullable: true),
                    benefit_code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    calculation = table.Column<short>(type: "smallint", nullable: false),
                    benefit_value = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    spend_unit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    minimum_spend = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    maximum_benefit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    cap_period = table.Column<short>(type: "smallint", nullable: true),
                    spend_channel = table.Column<short>(type: "smallint", nullable: false),
                    priority = table.Column<short>(type: "smallint", nullable: false),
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
                    table.PrimaryKey("pk_card_benefits", x => x.id);
                    table.CheckConstraint("ck_card_benefits_calculation", "(calculation = 1 AND benefit_value BETWEEN 0 AND 100 AND spend_unit IS NULL) OR (calculation = 2 AND benefit_value >= 0 AND COALESCE(spend_unit, 0) > 0 AND reward_program_id IS NOT NULL)");
                    table.CheckConstraint("ck_card_benefits_cap", "(maximum_benefit IS NULL AND cap_period IS NULL) OR (COALESCE(maximum_benefit, 0) > 0 AND COALESCE(cap_period, 0) BETWEEN 1 AND 4)");
                    table.CheckConstraint("ck_card_benefits_channel", "spend_channel BETWEEN 0 AND 2");
                    table.CheckConstraint("ck_card_benefits_minimum", "minimum_spend IS NULL OR minimum_spend >= 0");
                    table.CheckConstraint("ck_card_benefits_required", "TRIM(benefit_code) <> '' AND TRIM(source_url) <> ''");
                    table.CheckConstraint("ck_card_benefits_window", "valid_until IS NULL OR valid_until > valid_from");
                    table.ForeignKey(
                        name: "fk_card_benefits_card_products_card_product_id",
                        column: x => x.card_product_id,
                        principalTable: "card_products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_card_benefits_membership_plans_membership_plan_id",
                        column: x => x.membership_plan_id,
                        principalTable: "membership_plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_card_benefits_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_card_benefits_reward_programs_reward_program_id",
                        column: x => x.reward_program_id,
                        principalTable: "reward_programs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_card_benefits_membership_plan_id",
                table: "card_benefits",
                column: "membership_plan_id");

            migrationBuilder.CreateIndex(
                name: "ix_card_benefits_merchant_id",
                table: "card_benefits",
                column: "merchant_id");

            migrationBuilder.CreateIndex(
                name: "ix_card_benefits_reward_program_id",
                table: "card_benefits",
                column: "reward_program_id");

            migrationBuilder.CreateIndex(
                name: "uq_card_benefits_card_product_id_benefit_code_valid_from",
                table: "card_benefits",
                columns: new[] { "card_product_id", "benefit_code", "valid_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_reward_programs_bank_id_code",
                table: "reward_programs",
                columns: new[] { "bank_id", "code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "card_benefits");

            migrationBuilder.DropTable(
                name: "reward_programs");
        }
    }
}
