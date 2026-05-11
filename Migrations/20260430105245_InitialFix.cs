using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPzaMastilo.Migrations
{
    /// <inheritdoc />
    public partial class InitialFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_AspNetUsers_ClientID",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_TattooModels_TattooModelID",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "TattooModelID",
                table: "Bookings",
                newName: "TattooModelId");

            migrationBuilder.RenameColumn(
                name: "ClientID",
                table: "Bookings",
                newName: "ClientId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Bookings",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "TimeBooking",
                table: "Bookings",
                newName: "DateRegister");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_TattooModelID",
                table: "Bookings",
                newName: "IX_Bookings_TattooModelId");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_ClientID",
                table: "Bookings",
                newName: "IX_Bookings_ClientId");

            migrationBuilder.AlterColumn<int>(
                name: "TattooModelId",
                table: "Bookings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_AspNetUsers_ClientId",
                table: "Bookings",
                column: "ClientId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_TattooModels_TattooModelId",
                table: "Bookings",
                column: "TattooModelId",
                principalTable: "TattooModels",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_AspNetUsers_ClientId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_TattooModels_TattooModelId",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "TattooModelId",
                table: "Bookings",
                newName: "TattooModelID");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "Bookings",
                newName: "ClientID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Bookings",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "DateRegister",
                table: "Bookings",
                newName: "TimeBooking");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_TattooModelId",
                table: "Bookings",
                newName: "IX_Bookings_TattooModelID");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_ClientId",
                table: "Bookings",
                newName: "IX_Bookings_ClientID");

            migrationBuilder.AlterColumn<int>(
                name: "TattooModelID",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_AspNetUsers_ClientID",
                table: "Bookings",
                column: "ClientID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_TattooModels_TattooModelID",
                table: "Bookings",
                column: "TattooModelID",
                principalTable: "TattooModels",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
