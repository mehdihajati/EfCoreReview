using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class ForiegnKeysAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_Users_UserId",
                schema: "TestProject",
                table: "UserProducts");

            migrationBuilder.DropIndex(
                name: "IX_UserProducts_UserId",
                schema: "TestProject",
                table: "UserProducts");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "TestProject",
                table: "UserProducts");

            migrationBuilder.CreateIndex(
                name: "IX_UserProducts_SellerId",
                schema: "TestProject",
                table: "UserProducts",
                column: "SellerId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_Users_SellerId",
                schema: "TestProject",
                table: "UserProducts",
                column: "SellerId",
                principalSchema: "TestProject",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_Users_SellerId",
                schema: "TestProject",
                table: "UserProducts");

            migrationBuilder.DropIndex(
                name: "IX_UserProducts_SellerId",
                schema: "TestProject",
                table: "UserProducts");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                schema: "TestProject",
                table: "UserProducts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UserProducts_UserId",
                schema: "TestProject",
                table: "UserProducts",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_Users_UserId",
                schema: "TestProject",
                table: "UserProducts",
                column: "UserId",
                principalSchema: "TestProject",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
