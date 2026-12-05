using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RemesaSmart.Api.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureUsuarioHogarOneToOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_HogarId",
                table: "Usuarios");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_HogarId",
                table: "Usuarios",
                column: "HogarId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_HogarId",
                table: "Usuarios");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_HogarId",
                table: "Usuarios",
                column: "HogarId");
        }
    }
}
