using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiversidadeAPI.Migrations
{
    /// <inheritdoc />
    public partial class FourthCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Candidatos_Vagas_VagaId",
                table: "Candidatos");

            migrationBuilder.DropIndex(
                name: "IX_Candidatos_VagaId",
                table: "Candidatos");

            migrationBuilder.DropColumn(
                name: "VagaId",
                table: "Candidatos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VagaId",
                table: "Candidatos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_VagaId",
                table: "Candidatos",
                column: "VagaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidatos_Vagas_VagaId",
                table: "Candidatos",
                column: "VagaId",
                principalTable: "Vagas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
