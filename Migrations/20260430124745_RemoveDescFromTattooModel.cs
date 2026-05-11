using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPzaMastilo.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDescFromTattooModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Desc",
                table: "TattooModels");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Desc",
                table: "TattooModels",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
