using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Unova.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ResourceLanguageCodeUniqueIndex : Migration
    {
        /// <inheritdoc />
        //Los idiomas pasan de HasData a Seed/languages.json. No se borran porque hay usuarios que los usan
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetResources_LanguageID",
                table: "AspNetResources");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetResources_LanguageID_Code",
                table: "AspNetResources",
                columns: new[] { "LanguageID", "Code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetResources_LanguageID_Code",
                table: "AspNetResources");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetResources_LanguageID",
                table: "AspNetResources",
                column: "LanguageID");
        }
    }
}
