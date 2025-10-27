using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiversidadeAPI.Migrations
{
    /// <inheritdoc />
    public partial class SecondCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ColaboradorTreinamentos",
                table: "ColaboradorTreinamentos");

            migrationBuilder.DropIndex(
                name: "IX_ColaboradorTreinamentos_ColaboradorId",
                table: "ColaboradorTreinamentos");

            migrationBuilder.DropColumn(
                name: "DataLimite",
                table: "Treinamentos");

            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "Treinamentos");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ColaboradorTreinamentos");

            migrationBuilder.DropColumn(
                name: "DataConclusao",
                table: "ColaboradorTreinamentos");

            migrationBuilder.DropColumn(
                name: "DataAdmissao",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "Departamento",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "OrientacaoSexual",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "Raca",
                table: "Colaboradores");

            migrationBuilder.RenameColumn(
                name: "Titulo",
                table: "Treinamentos",
                newName: "Nome");

            migrationBuilder.AlterColumn<int>(
                name: "Genero",
                table: "Colaboradores",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "Etnia",
                table: "Colaboradores",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Geracao",
                table: "Colaboradores",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Sexualidade",
                table: "Colaboradores",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ColaboradorTreinamentos",
                table: "ColaboradorTreinamentos",
                columns: new[] { "ColaboradorId", "TreinamentoId" });

            migrationBuilder.CreateTable(
                name: "Vagas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EhVagaDiversidade = table.Column<bool>(type: "bit", nullable: false),
                    GeneroPreferido = table.Column<int>(type: "int", nullable: true),
                    EtniaPreferida = table.Column<int>(type: "int", nullable: true),
                    SexualidadePreferida = table.Column<int>(type: "int", nullable: true),
                    PCDPreferido = table.Column<bool>(type: "bit", nullable: true),
                    GeracaoPreferida = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vagas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Candidatos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genero = table.Column<int>(type: "int", nullable: false),
                    Etnia = table.Column<int>(type: "int", nullable: false),
                    Sexualidade = table.Column<int>(type: "int", nullable: false),
                    Geracao = table.Column<int>(type: "int", nullable: false),
                    PCD = table.Column<bool>(type: "bit", nullable: false),
                    VagaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Candidatos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Candidatos_Vagas_VagaId",
                        column: x => x.VagaId,
                        principalTable: "Vagas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_VagaId",
                table: "Candidatos",
                column: "VagaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Candidatos");

            migrationBuilder.DropTable(
                name: "Vagas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ColaboradorTreinamentos",
                table: "ColaboradorTreinamentos");

            migrationBuilder.DropColumn(
                name: "Etnia",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "Geracao",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "Sexualidade",
                table: "Colaboradores");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Treinamentos",
                newName: "Titulo");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataLimite",
                table: "Treinamentos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "Treinamentos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "ColaboradorTreinamentos",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataConclusao",
                table: "ColaboradorTreinamentos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "Genero",
                table: "Colaboradores",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAdmissao",
                table: "Colaboradores",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Departamento",
                table: "Colaboradores",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OrientacaoSexual",
                table: "Colaboradores",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Raca",
                table: "Colaboradores",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ColaboradorTreinamentos",
                table: "ColaboradorTreinamentos",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ColaboradorTreinamentos_ColaboradorId",
                table: "ColaboradorTreinamentos",
                column: "ColaboradorId");
        }
    }
}
