using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CluelessCloset.Data.Migrations
{
    /// <inheritdoc />
    public partial class DropOutfitDateWorn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateWorn",
                table: "Outfits");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateWorn",
                table: "Outfits",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            // Hand-written: on rollback, put back each outfit's most recent wear date
            // (or its CreatedAt if it was never worn).
            migrationBuilder.Sql(
                "UPDATE Outfits SET DateWorn = COALESCE(" +
                "(SELECT MAX(WornOn) FROM OutfitWears WHERE OutfitWears.OutfitId = Outfits.Id), CreatedAt);");
        }
    }
}
