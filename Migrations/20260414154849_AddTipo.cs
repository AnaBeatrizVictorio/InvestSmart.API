using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InvestSmart.API.Migrations
{
    /// <inheritdoc />
    public partial class AddTipo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Tipo",
                table: "Investimentos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Investimentos");
        }
    }
}
