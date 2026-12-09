using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RemesaSmart.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarHogarIdAGasto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
        migrationBuilder.AddColumn<int>(
            name: "HogarId",
            table: "Gastos",
            type: "integer",
            nullable: false);
        migrationBuilder.CreateIndex(
                name: "IX_Gastos_HogarId",
                table: "Gastos",
                column: "HogarId");

        migrationBuilder.AddForeignKey(
                name: "FK_Gastos_Hogares_HogarId",
                table: "Gastos",
                column: "HogarId",
                principalTable: "Hogares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gastos_Hogares_HogarId",
                table: "Gastos");

            migrationBuilder.DropIndex(
                name: "IX_Gastos_HogarId",
                table: "Gastos");

            migrationBuilder.DropColumn(
                name: "HogarId",
                table: "Gastos");
        }
    }
}
