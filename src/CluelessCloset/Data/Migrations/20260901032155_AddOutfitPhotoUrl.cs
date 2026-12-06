using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CluelessCloset.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOutfitPhotoUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "photoUrl",
                table: "Outfits",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "photoUrl",
                table: "Outfits");
        }
    }
}
