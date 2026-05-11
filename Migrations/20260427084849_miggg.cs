using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPzaMastilo.Migrations
{
    /// <inheritdoc />
    public partial class miggg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "TattooModels");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Date",
                table: "TattooModels",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
