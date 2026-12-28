using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YMH219_SporSalonu.Migrations
{
    /// <inheritdoc />
    public partial class TelefonBenzersiz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Uyeler_Telefon",
                table: "Uyeler",
                column: "Telefon",
                unique: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_Uyeler_Telefon", table: "Uyeler");
        }
    }
}
