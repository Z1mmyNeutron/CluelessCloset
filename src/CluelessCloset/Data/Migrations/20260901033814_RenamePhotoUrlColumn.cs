using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CluelessCloset.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenamePhotoUrlColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "photoUrl",
                table: "Outfits",
                newName: "PhotoUrl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PhotoUrl",
                table: "Outfits",
                newName: "photoUrl");
        }
    }
}
