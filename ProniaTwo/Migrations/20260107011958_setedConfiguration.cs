using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProniaTwo.Migrations
{
    /// <inheritdoc />
    public partial class setedConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Productt_Price",
                table: "Productts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Productt_Price",
                table: "Productts",
                sql: "[Price]>0");
        }
    }
}
