using EstoqueOficina.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EstoqueOficina.Data;

public static class AppDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync();

        var passwordHasher = new PasswordHasher<Usuario>();
        var mecanico = await dbContext.Usuarios.SingleOrDefaultAsync(usuario => usuario.Login == "mecanico");
        if (mecanico is null)
        {
            var usuario = new Usuario("Mecânico de Demonstração", "mecanico", string.Empty, PerfilUsuario.MECANICO);
            mecanico = new Usuario(usuario.Nome, usuario.Login, passwordHasher.HashPassword(usuario, "Mecanico123!"), usuario.Perfil);
            dbContext.Usuarios.Add(mecanico);
        }

        var responsavel = await dbContext.Usuarios.SingleOrDefaultAsync(usuario => usuario.Login == "estoque");
        if (responsavel is null)
        {
            var usuario = new Usuario("Responsável de Demonstração", "estoque", string.Empty, PerfilUsuario.RESPONSAVEL_ESTOQUE);
            responsavel = new Usuario(usuario.Nome, usuario.Login, passwordHasher.HashPassword(usuario, "Estoque123!"), usuario.Perfil);
            dbContext.Usuarios.Add(responsavel);
        }

        await dbContext.SaveChangesAsync();

        var nomesCategorias = new[] { "Lubrificantes", "Filtros", "Fixação", "Fluidos" };
        foreach (var nome in nomesCategorias)
        {
            if (!await dbContext.Categorias.AnyAsync(categoria => categoria.Nome == nome))
            {
                dbContext.Categorias.Add(new Categoria(nome));
            }
        }

        await dbContext.SaveChangesAsync();

        var categorias = await dbContext.Categorias.ToDictionaryAsync(categoria => categoria.Nome);
        var dadosPecas = new[]
        {
            new PecaSeed("AGUA-001", "Água destilada", "L", 2m, 10m, 2.50m, "Fluidos"),
            new PecaSeed("OLEO-001", "Óleo de motor 5W30", "L", 5m, 20m, 39.90m, "Lubrificantes"),
            new PecaSeed("OLEO-002", "Fluido de freio DOT 4", "L", 2m, 6m, 22.75m, "Fluidos"),
            new PecaSeed("LUB-001", "Graxa multiuso", "kg", 1m, 4.5m, 18.50m, "Lubrificantes"),
            new PecaSeed("FILT-001", "Filtro de óleo", "un", 4m, 12m, 24.90m, "Filtros"),
            new PecaSeed("FILT-002", "Filtro de ar", "un", 3m, 8m, 19.90m, "Filtros"),
            new PecaSeed("FILT-003", "Filtro de combustível", "un", 3m, 0m, 31.50m, "Filtros"),
            new PecaSeed("FIXA-001", "Parafuso M8", "un", 10m, 50m, 0.75m, "Fixação"),
            new PecaSeed("FIXA-002", "Porca M8", "un", 10m, 5m, 0.50m, "Fixação"),
            new PecaSeed("FIXA-003", "Arruela M8", "un", 10m, 2m, 0.25m, "Fixação")
        };

        foreach (var dado in dadosPecas)
        {
            var existente = await dbContext.Pecas.SingleOrDefaultAsync(peca => peca.Codigo == dado.Codigo);
            if (existente is not null)
            {
                if (existente.PrecoUnitario == 0m)
                {
                    existente.AtualizarPrecoUnitario(dado.PrecoUnitario);
                }

                continue;
            }

            var peca = new Peca(
                dado.Codigo,
                dado.Nome,
                dado.UnidadeMedida,
                dado.EstoqueMinimo,
                categorias[dado.Categoria].Id,
                dado.PrecoUnitario);
            dbContext.Pecas.Add(peca);
            if (dado.SaldoInicial > 0)
            {
                peca.Adicionar(dado.SaldoInicial);
                dbContext.Movimentacoes.Add(new Movimentacao(
                    TipoMovimentacao.ENTRADA,
                    dado.SaldoInicial,
                    DateTime.Now,
                    "Saldo inicial de demonstração",
                    peca,
                    responsavel));
            }
        }

        await dbContext.SaveChangesAsync();

        var aguaDestilada = await dbContext.Pecas.SingleOrDefaultAsync(peca => peca.Codigo == "AGUA-001");
        if (aguaDestilada is not null
            && aguaDestilada.Status != StatusPeca.INATIVA
            && aguaDestilada.QuantidadeAtual >= 2m
            && !await dbContext.Movimentacoes.AnyAsync(movimentacao =>
                movimentacao.PecaId == aguaDestilada.Id
                && movimentacao.Observacao == "Saída de demonstração"))
        {
            aguaDestilada.Retirar(2m);
            dbContext.Movimentacoes.Add(new Movimentacao(
                TipoMovimentacao.SAIDA,
                2m,
                DateTime.Now,
                "Saída de demonstração",
                aguaDestilada,
                responsavel));
        }

        await dbContext.SaveChangesAsync();
    }

    private sealed record PecaSeed(
        string Codigo,
        string Nome,
        string UnidadeMedida,
        decimal EstoqueMinimo,
        decimal SaldoInicial,
        decimal PrecoUnitario,
        string Categoria);
}
