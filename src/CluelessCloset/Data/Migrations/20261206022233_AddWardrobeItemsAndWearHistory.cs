using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CluelessCloset.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddWardrobeItemsAndWearHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Outfits_Brands_BrandId",
                table: "Outfits");

            migrationBuilder.AlterColumn<int>(
                name: "BrandId",
                table: "Outfits",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Outfits",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsFavorite",
                table: "Outfits",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Outfits",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Occasion",
                table: "Outfits",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ClothingItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    Color = table.Column<string>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: false),
                    PhotoUrl = table.Column<string>(type: "TEXT", nullable: true),
                    IsFavorite = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BrandId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClothingItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClothingItems_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "OutfitWears",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    WornOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Note = table.Column<string>(type: "TEXT", nullable: false),
                    OutfitId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutfitWears", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OutfitWears_Outfits_OutfitId",
                        column: x => x.OutfitId,
                        principalTable: "Outfits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OutfitItems",
                columns: table => new
                {
                    ItemsId = table.Column<int>(type: "INTEGER", nullable: false),
                    OutfitsId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutfitItems", x => new { x.ItemsId, x.OutfitsId });
                    table.ForeignKey(
                        name: "FK_OutfitItems_ClothingItems_ItemsId",
                        column: x => x.ItemsId,
                        principalTable: "ClothingItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OutfitItems_Outfits_OutfitsId",
                        column: x => x.OutfitsId,
                        principalTable: "Outfits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClothingItems_BrandId",
                table: "ClothingItems",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_OutfitItems_OutfitsId",
                table: "OutfitItems",
                column: "OutfitsId");

            migrationBuilder.CreateIndex(
                name: "IX_OutfitWears_OutfitId",
                table: "OutfitWears",
                column: "OutfitId");

            // ---- Hand-written data migration ----------------------------------
            // Before this migration an outfit had a single DateWorn. Copy it into
            // the new wear history so "previously worn" keeps every existing date,
            // and use it as the outfit's CreatedAt so the lookbook sorts sensibly.
            // The DateWorn column itself is dropped by the next migration
            // (DropOutfitDateWorn), so this copy is guaranteed to run first.
            migrationBuilder.Sql(
                "INSERT INTO OutfitWears (WornOn, Note, OutfitId) " +
                "SELECT DateWorn, '', Id FROM Outfits;");
            migrationBuilder.Sql("UPDATE Outfits SET CreatedAt = DateWorn;");

            migrationBuilder.AddForeignKey(
                name: "FK_Outfits_Brands_BrandId",
                table: "Outfits",
                column: "BrandId",
                principalTable: "Brands",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Outfits_Brands_BrandId",
                table: "Outfits");

            migrationBuilder.DropTable(
                name: "OutfitItems");

            migrationBuilder.DropTable(
                name: "OutfitWears");

            migrationBuilder.DropTable(
                name: "ClothingItems");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Outfits");

            migrationBuilder.DropColumn(
                name: "IsFavorite",
                table: "Outfits");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Outfits");

            migrationBuilder.DropColumn(
                name: "Occasion",
                table: "Outfits");

            migrationBuilder.AlterColumn<int>(
                name: "BrandId",
                table: "Outfits",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Outfits_Brands_BrandId",
                table: "Outfits",
                column: "BrandId",
                principalTable: "Brands",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
