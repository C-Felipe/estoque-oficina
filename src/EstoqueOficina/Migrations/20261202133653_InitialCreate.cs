using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstoqueOficina.Migrations;

/// <inheritdoc />
public partial class _20261202133653_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categorias",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categorias", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                Login = table.Column<string>(type: "TEXT", nullable: false),
                SenhaHash = table.Column<string>(type: "TEXT", nullable: false),
                Perfil = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Pecas",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Codigo = table.Column<string>(type: "TEXT", nullable: false),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                UnidadeMedida = table.Column<string>(type: "TEXT", nullable: false),
                QuantidadeAtual = table.Column<decimal>(type: "TEXT", precision: 18, scale: 3, nullable: false),
                EstoqueMinimo = table.Column<decimal>(type: "TEXT", precision: 18, scale: 3, nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                CategoriaId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pecas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Pecas_Categorias_CategoriaId",
                    column: x => x.CategoriaId,
                    principalTable: "Categorias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Movimentacoes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Tipo = table.Column<int>(type: "INTEGER", nullable: false),
                Quantidade = table.Column<decimal>(type: "TEXT", precision: 18, scale: 3, nullable: false),
                DataHora = table.Column<DateTime>(type: "TEXT", nullable: false),
                Observacao = table.Column<string>(type: "TEXT", nullable: true),
                PecaId = table.Column<int>(type: "INTEGER", nullable: false),
                UsuarioId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Movimentacoes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Movimentacoes_Pecas_PecaId",
                    column: x => x.PecaId,
                    principalTable: "Pecas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Movimentacoes_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Movimentacoes_PecaId",
            table: "Movimentacoes",
            column: "PecaId");

        migrationBuilder.CreateIndex(
            name: "IX_Movimentacoes_UsuarioId",
            table: "Movimentacoes",
            column: "UsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Pecas_CategoriaId",
            table: "Pecas",
            column: "CategoriaId");

        migrationBuilder.CreateIndex(
            name: "IX_Pecas_Codigo",
            table: "Pecas",
            column: "Codigo",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Movimentacoes");

        migrationBuilder.DropTable(
            name: "Pecas");

        migrationBuilder.DropTable(
            name: "Usuarios");

        migrationBuilder.DropTable(
            name: "Categorias");
    }
}
