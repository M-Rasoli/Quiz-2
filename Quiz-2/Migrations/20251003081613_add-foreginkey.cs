using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quiz_2.Migrations
{
    /// <inheritdoc />
    public partial class addforeginkey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Cards_DestinationCardCardNumber",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Cards_SourceCardCardNumber",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_DestinationCardCardNumber",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_SourceCardCardNumber",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "DestinationCardCardNumber",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SourceCardCardNumber",
                table: "Transactions");

            migrationBuilder.AlterColumn<string>(
                name: "SourceCardNumber",
                table: "Transactions",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DestinationCardNumber",
                table: "Transactions",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_DestinationCardNumber",
                table: "Transactions",
                column: "DestinationCardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_SourceCardNumber",
                table: "Transactions",
                column: "SourceCardNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Cards_DestinationCardNumber",
                table: "Transactions",
                column: "DestinationCardNumber",
                principalTable: "Cards",
                principalColumn: "CardNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Cards_SourceCardNumber",
                table: "Transactions",
                column: "SourceCardNumber",
                principalTable: "Cards",
                principalColumn: "CardNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Cards_DestinationCardNumber",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Cards_SourceCardNumber",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_DestinationCardNumber",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_SourceCardNumber",
                table: "Transactions");

            migrationBuilder.AlterColumn<string>(
                name: "SourceCardNumber",
                table: "Transactions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "DestinationCardNumber",
                table: "Transactions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "DestinationCardCardNumber",
                table: "Transactions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SourceCardCardNumber",
                table: "Transactions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_DestinationCardCardNumber",
                table: "Transactions",
                column: "DestinationCardCardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_SourceCardCardNumber",
                table: "Transactions",
                column: "SourceCardCardNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Cards_DestinationCardCardNumber",
                table: "Transactions",
                column: "DestinationCardCardNumber",
                principalTable: "Cards",
                principalColumn: "CardNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Cards_SourceCardCardNumber",
                table: "Transactions",
                column: "SourceCardCardNumber",
                principalTable: "Cards",
                principalColumn: "CardNumber");
        }
    }
}
