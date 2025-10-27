using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiversidadeAPI.Migrations
{
    /// <inheritdoc />
    public partial class ThirdCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Titulo",
                table: "Vagas",
                newName: "Nome");

            migrationBuilder.RenameColumn(
                name: "SexualidadePreferida",
                table: "Vagas",
                newName: "SexualidadeDesejada");

            migrationBuilder.RenameColumn(
                name: "PCDPreferido",
                table: "Vagas",
                newName: "PCDDesejado");

            migrationBuilder.RenameColumn(
                name: "GeracaoPreferida",
                table: "Vagas",
                newName: "GeracaoDesejada");

            migrationBuilder.RenameColumn(
                name: "GeneroPreferido",
                table: "Vagas",
                newName: "GeneroDesejado");

            migrationBuilder.RenameColumn(
                name: "EtniaPreferida",
                table: "Vagas",
                newName: "EtniaDesejada");

            migrationBuilder.RenameColumn(
                name: "EhVagaDiversidade",
                table: "Vagas",
                newName: "VagaDeDiversidade");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VagaDeDiversidade",
                table: "Vagas",
                newName: "EhVagaDiversidade");

            migrationBuilder.RenameColumn(
                name: "SexualidadeDesejada",
                table: "Vagas",
                newName: "SexualidadePreferida");

            migrationBuilder.RenameColumn(
                name: "PCDDesejado",
                table: "Vagas",
                newName: "PCDPreferido");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Vagas",
                newName: "Titulo");

            migrationBuilder.RenameColumn(
                name: "GeracaoDesejada",
                table: "Vagas",
                newName: "GeracaoPreferida");

            migrationBuilder.RenameColumn(
                name: "GeneroDesejado",
                table: "Vagas",
                newName: "GeneroPreferido");

            migrationBuilder.RenameColumn(
                name: "EtniaDesejada",
                table: "Vagas",
                newName: "EtniaPreferida");
        }
    }
}
