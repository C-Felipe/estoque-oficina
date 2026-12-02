using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstoqueOficina.Migrations;

/// <inheritdoc />
public partial class _20261202184128_CategoriaNomeUnico : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Categorias_Nome",
            table: "Categorias",
            column: "Nome",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Categorias_Nome",
            table: "Categorias");
    }
}
