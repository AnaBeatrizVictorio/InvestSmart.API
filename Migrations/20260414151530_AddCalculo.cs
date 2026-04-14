using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InvestSmart.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCalculo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Lucro",
                table: "Investimentos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorFinal",
                table: "Investimentos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Lucro",
                table: "Investimentos");

            migrationBuilder.DropColumn(
                name: "ValorFinal",
                table: "Investimentos");
        }
    }
}
