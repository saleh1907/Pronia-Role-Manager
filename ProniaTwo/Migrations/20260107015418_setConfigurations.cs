using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProniaTwo.Migrations
{
    /// <inheritdoc />
    public partial class setConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductImages_Productts_ProducttId",
                table: "ProductImages");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductTags_Productts_ProducttId",
                table: "ProductTags");

            migrationBuilder.DropIndex(
                name: "IX_ProductTags_ProducttId",
                table: "ProductTags");

            migrationBuilder.DropIndex(
                name: "IX_ProductImages_ProducttId",
                table: "ProductImages");

            migrationBuilder.DropColumn(
                name: "ProducttId",
                table: "ProductTags");

            migrationBuilder.DropColumn(
                name: "ProducttId",
                table: "ProductImages");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTags_ProductId",
                table: "ProductTags",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId",
                table: "ProductImages",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductImages_Productts_ProductId",
                table: "ProductImages",
                column: "ProductId",
                principalTable: "Productts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductTags_Productts_ProductId",
                table: "ProductTags",
                column: "ProductId",
                principalTable: "Productts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductImages_Productts_ProductId",
                table: "ProductImages");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductTags_Productts_ProductId",
                table: "ProductTags");

            migrationBuilder.DropIndex(
                name: "IX_ProductTags_ProductId",
                table: "ProductTags");

            migrationBuilder.DropIndex(
                name: "IX_ProductImages_ProductId",
                table: "ProductImages");

            migrationBuilder.AddColumn<int>(
                name: "ProducttId",
                table: "ProductTags",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProducttId",
                table: "ProductImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ProductTags_ProducttId",
                table: "ProductTags",
                column: "ProducttId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProducttId",
                table: "ProductImages",
                column: "ProducttId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductImages_Productts_ProducttId",
                table: "ProductImages",
                column: "ProducttId",
                principalTable: "Productts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductTags_Productts_ProducttId",
                table: "ProductTags",
                column: "ProducttId",
                principalTable: "Productts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
