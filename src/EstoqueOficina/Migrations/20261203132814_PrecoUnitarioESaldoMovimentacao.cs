using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstoqueOficina.Migrations;

/// <inheritdoc />
public partial class _20261203132814_PrecoUnitarioESaldoMovimentacao : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "PrecoUnitario",
            table: "Pecas",
            type: "TEXT",
            precision: 18,
            scale: 2,
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.AddColumn<decimal>(
            name: "PrecoUnitario",
            table: "Movimentacoes",
            type: "TEXT",
            precision: 18,
            scale: 2,
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.AddColumn<decimal>(
            name: "SaldoApos",
            table: "Movimentacoes",
            type: "TEXT",
            precision: 18,
            scale: 3,
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.Sql(
            "UPDATE Pecas SET PrecoUnitario = 2.50 WHERE Codigo = 'AGUA-001' AND PrecoUnitario = 0;" +
            "UPDATE Pecas SET PrecoUnitario = 39.90 WHERE Codigo = 'OLEO-001' AND PrecoUnitario = 0;" +
            "UPDATE Pecas SET PrecoUnitario = 22.75 WHERE Codigo = 'OLEO-002' AND PrecoUnitario = 0;" +
            "UPDATE Pecas SET PrecoUnitario = 18.50 WHERE Codigo = 'LUB-001' AND PrecoUnitario = 0;" +
            "UPDATE Pecas SET PrecoUnitario = 24.90 WHERE Codigo = 'FILT-001' AND PrecoUnitario = 0;" +
            "UPDATE Pecas SET PrecoUnitario = 19.90 WHERE Codigo = 'FILT-002' AND PrecoUnitario = 0;" +
            "UPDATE Pecas SET PrecoUnitario = 31.50 WHERE Codigo = 'FILT-003' AND PrecoUnitario = 0;" +
            "UPDATE Pecas SET PrecoUnitario = 0.75 WHERE Codigo = 'FIXA-001' AND PrecoUnitario = 0;" +
            "UPDATE Pecas SET PrecoUnitario = 0.50 WHERE Codigo = 'FIXA-002' AND PrecoUnitario = 0;" +
            "UPDATE Pecas SET PrecoUnitario = 0.25 WHERE Codigo = 'FIXA-003' AND PrecoUnitario = 0;" +
            "UPDATE Movimentacoes SET PrecoUnitario = (" +
            "SELECT PrecoUnitario FROM Pecas WHERE Pecas.Id = Movimentacoes.PecaId);" +
            "UPDATE Movimentacoes SET SaldoApos = (" +
            "SELECT SUM(CASE WHEN anterior.Tipo = 0 THEN anterior.Quantidade ELSE -anterior.Quantidade END) " +
            "FROM Movimentacoes AS anterior " +
            "WHERE anterior.PecaId = Movimentacoes.PecaId " +
            "AND (anterior.DataHora < Movimentacoes.DataHora " +
            "OR (anterior.DataHora = Movimentacoes.DataHora AND anterior.Id <= Movimentacoes.Id)));");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PrecoUnitario",
            table: "Pecas");

        migrationBuilder.DropColumn(
            name: "PrecoUnitario",
            table: "Movimentacoes");

        migrationBuilder.DropColumn(
            name: "SaldoApos",
            table: "Movimentacoes");
    }
}
