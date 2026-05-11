using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPzaMastilo.Migrations
{
    /// <inheritdoc />
    public partial class AddSizeAndBodyPartToBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Style",
                table: "TattooModels");

            migrationBuilder.AddColumn<string>(
                name: "BodyPart",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SuggestedSize",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyPart",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "SuggestedSize",
                table: "Bookings");

            migrationBuilder.AddColumn<string>(
                name: "Style",
                table: "TattooModels",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
