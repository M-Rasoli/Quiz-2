using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quiz_2.Migrations
{
    /// <inheritdoc />
    public partial class addDailylimmit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "DailyLimmit",
                table: "Cards",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "CardNumber",
                keyValue: "6219861911221122",
                column: "DailyLimmit",
                value: 0f);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "CardNumber",
                keyValue: "6219861933443344",
                column: "DailyLimmit",
                value: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DailyLimmit",
                table: "Cards");
        }
    }
}
