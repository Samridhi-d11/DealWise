using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DealWise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOfferCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "eligible_kinds",
                table: "offers",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "eligible_kinds",
                table: "offers");
        }
    }
}
