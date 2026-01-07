using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProniaTwo.Migrations
{
    /// <inheritdoc />
    public partial class ChangeOndeleteActionProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Productts_Categories_CategoryId",
                table: "Productts");

            migrationBuilder.DropIndex(
                name: "IX_Productts_CategoryId",
                table: "Productts");

            migrationBuilder.AddColumn<string>(
                name: "CategorySlug",
                table: "Productts",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Categories",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Categories_Slug",
                table: "Categories",
                column: "Slug");

            migrationBuilder.CreateIndex(
                name: "IX_Productts_CategorySlug",
                table: "Productts",
                column: "CategorySlug");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Productt_Name",
                table: "Productts",
                sql: "LEN[Name]>3");

            migrationBuilder.AddForeignKey(
                name: "FK_Productts_Categories_CategorySlug",
                table: "Productts",
                column: "CategorySlug",
                principalTable: "Categories",
                principalColumn: "Slug",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Productts_Categories_CategorySlug",
                table: "Productts");

            migrationBuilder.DropIndex(
                name: "IX_Productts_CategorySlug",
                table: "Productts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Productt_Name",
                table: "Productts");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Categories_Slug",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "CategorySlug",
                table: "Productts");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Categories");

            migrationBuilder.CreateIndex(
                name: "IX_Productts_CategoryId",
                table: "Productts",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Productts_Categories_CategoryId",
                table: "Productts",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
