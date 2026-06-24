using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Advertisment.Data.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_advertisers_User_userId",
                table: "advertisers");

            migrationBuilder.DropForeignKey(
                name: "FK_advertisers_routes_Routeid",
                table: "advertisers");

            migrationBuilder.RenameColumn(
                name: "userId",
                table: "advertisers",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_advertisers_userId",
                table: "advertisers",
                newName: "IX_advertisers_UserId");

            migrationBuilder.AlterColumn<int>(
                name: "Routeid",
                table: "advertisers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_advertisers_User_UserId",
                table: "advertisers",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_advertisers_routes_Routeid",
                table: "advertisers",
                column: "Routeid",
                principalTable: "routes",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_advertisers_User_UserId",
                table: "advertisers");

            migrationBuilder.DropForeignKey(
                name: "FK_advertisers_routes_Routeid",
                table: "advertisers");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "advertisers",
                newName: "userId");

            migrationBuilder.RenameIndex(
                name: "IX_advertisers_UserId",
                table: "advertisers",
                newName: "IX_advertisers_userId");

            migrationBuilder.AlterColumn<int>(
                name: "Routeid",
                table: "advertisers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_advertisers_User_userId",
                table: "advertisers",
                column: "userId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_advertisers_routes_Routeid",
                table: "advertisers",
                column: "Routeid",
                principalTable: "routes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
