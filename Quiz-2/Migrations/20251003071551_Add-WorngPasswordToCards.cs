using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quiz_2.Migrations
{
    /// <inheritdoc />
    public partial class AddWorngPasswordToCards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WorngPassword",
                table: "Cards",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "CardNumber",
                keyValue: "6219861911221122",
                column: "WorngPassword",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "CardNumber",
                keyValue: "6219861933443344",
                column: "WorngPassword",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WorngPassword",
                table: "Cards");
        }
    }
}
