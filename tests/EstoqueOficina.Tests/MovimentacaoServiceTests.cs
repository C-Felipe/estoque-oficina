using EstoqueOficina.Data;
using EstoqueOficina.Models;
using EstoqueOficina.Repositories;
using EstoqueOficina.Services;
using System.Reflection;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EstoqueOficina.Tests;

public class MovimentacaoServiceTests
{
    [Fact]
    public void RegistrarSaida_ComSaldoSuficiente_AtualizaSaldoEGravaMovimentacao()
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 10m, 2m);

        var resultado = CriarServico(banco.DbContext)
            .RegistrarSaida(peca.Id, 4m, banco.UsuarioId, "Uso");

        Assert.Equal(6m, resultado.Movimentacao.Peca.QuantidadeAtual);
        Assert.Equal(6m, resultado.Movimentacao.SaldoApos);
        Assert.Equal(2.50m, resultado.Movimentacao.PrecoUnitario);
        Assert.Equal(10m, resultado.Movimentacao.ValorTotal);
        Assert.Equal(TipoMovimentacao.SAIDA, resultado.Movimentacao.Tipo);
        Assert.False(resultado.AlertaEstoqueBaixo);
        Assert.Equal(6m, banco.DbContext.Pecas.Find(peca.Id)!.QuantidadeAtual);
        Assert.Single(new MovimentacaoRepository(banco.DbContext).ListarPorPeca(peca.Id));
    }

    [Fact]
    public void RegistrarSaida_SaldoInsuficiente_NaoAlteraSaldoNemGravaMovimentacao()
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 3m, 1m);
        var servico = CriarServico(banco.DbContext);

        var excecao = Assert.Throws<InvalidOperationException>(() =>
            servico.RegistrarSaida(peca.Id, 4m, banco.UsuarioId, null));

        Assert.Equal("Saldo insuficiente", excecao.Message);
        banco.DbContext.ChangeTracker.Clear();
        Assert.Equal(3m, banco.DbContext.Pecas.Find(peca.Id)!.QuantidadeAtual);
        Assert.Empty(new MovimentacaoRepository(banco.DbContext).ListarPorPeca(peca.Id));
    }

    [Fact]
    public void RegistrarSaida_SaldoFicaNoMinimo_GeraAlertaEAtualizaStatus()
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 10m, 6m);

        var resultado = CriarServico(banco.DbContext)
            .RegistrarSaida(peca.Id, 4m, banco.UsuarioId, null);

        Assert.True(resultado.AlertaEstoqueBaixo);
        Assert.Equal(6m, resultado.Movimentacao.Peca.QuantidadeAtual);
        Assert.Equal(StatusPeca.ESTOQUE_BAIXO, resultado.Movimentacao.Peca.Status);
    }

    [Fact]
    public void RegistrarSaida_SaldoZerado_GeraAlertaSemAlterarStatusSemEstoque()
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 4m, 2m);

        var resultado = CriarServico(banco.DbContext)
            .RegistrarSaida(peca.Id, 4m, banco.UsuarioId, null);

        Assert.True(resultado.AlertaEstoqueBaixo);
        Assert.Equal(0m, resultado.Movimentacao.Peca.QuantidadeAtual);
        Assert.Equal(StatusPeca.SEM_ESTOQUE, resultado.Movimentacao.Peca.Status);
    }

    [Fact]
    public void RegistrarEntrada_PecaSemEstoque_TornaSaldoDisponivel()
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 0m, 5m);

        var resultado = CriarServico(banco.DbContext)
            .RegistrarEntrada(peca.Id, 20m, banco.UsuarioId, "Reposição");

        Assert.Equal(TipoMovimentacao.ENTRADA, resultado.Movimentacao.Tipo);
        Assert.Equal(20m, resultado.Movimentacao.Peca.QuantidadeAtual);
        Assert.Equal(20m, resultado.Movimentacao.SaldoApos);
        Assert.Equal(2.50m, resultado.Movimentacao.PrecoUnitario);
        Assert.Equal(50m, resultado.Movimentacao.ValorTotal);
        Assert.Equal(StatusPeca.DISPONIVEL, resultado.Movimentacao.Peca.Status);
        Assert.False(resultado.AlertaEstoqueBaixo);
    }

    [Fact]
    public void RegistrarEntrada_PrecoInformadoAtualizaPecaESnapshotDoHistorico()
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 0m, 1m, 1.25m);
        var servico = CriarServico(banco.DbContext);

        var resultado = servico.RegistrarEntrada(peca.Id, 2m, banco.UsuarioId, null, 3.45m);

        Assert.Equal(3.45m, resultado.Movimentacao.Peca.PrecoUnitario);
        Assert.Equal(3.45m, resultado.Movimentacao.PrecoUnitario);
        Assert.Equal(2m, resultado.Movimentacao.SaldoApos);
        Assert.Equal(6.90m, resultado.Movimentacao.ValorTotal);

        peca.AtualizarPrecoUnitario(8.99m);
        new PecaRepository(banco.DbContext).Salvar(peca);
        var movimentacaoSalva = new MovimentacaoRepository(banco.DbContext).ListarPorPeca(peca.Id).Single();

        Assert.Equal(3.45m, movimentacaoSalva.PrecoUnitario);
        Assert.Equal(2m, movimentacaoSalva.SaldoApos);
        Assert.Equal(6.90m, movimentacaoSalva.ValorTotal);
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(true, -1)]
    [InlineData(false, 0)]
    [InlineData(false, -1)]
    public void RegistrarMovimentacao_QuantidadeNaoPositiva_ERecusada(bool entrada, decimal quantidade)
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 10m, 2m);
        var servico = CriarServico(banco.DbContext);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            if (entrada)
            {
                servico.RegistrarEntrada(peca.Id, quantidade, banco.UsuarioId, null);
            }
            else
            {
                servico.RegistrarSaida(peca.Id, quantidade, banco.UsuarioId, null);
            }
        });

        banco.DbContext.ChangeTracker.Clear();
        Assert.Equal(10m, banco.DbContext.Pecas.Find(peca.Id)!.QuantidadeAtual);
        Assert.Empty(new MovimentacaoRepository(banco.DbContext).ListarPorPeca(peca.Id));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RegistrarMovimentacao_PecaInativa_RespondeComoNaoEncontrada(bool entrada)
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 0m, 2m);
        peca.Desativar();
        new PecaRepository(banco.DbContext).Salvar(peca);
        var servico = CriarServico(banco.DbContext);

        var excecao = Assert.Throws<InvalidOperationException>(() =>
        {
            if (entrada)
            {
                servico.RegistrarEntrada(peca.Id, 1m, banco.UsuarioId, null);
            }
            else
            {
                servico.RegistrarSaida(peca.Id, 1m, banco.UsuarioId, null);
            }
        });

        Assert.Equal("Peça não encontrada", excecao.Message);
        Assert.Empty(new MovimentacaoRepository(banco.DbContext).ListarPorPeca(peca.Id));
    }

    [Fact]
    public void RegistrarSaida_FalhaAoSalvarMovimentacao_DesfazAlteracaoDoSaldo()
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 10m, 2m);
        banco.DbContext.Database.ExecuteSqlRaw(
            "CREATE TRIGGER falhar_movimentacao BEFORE INSERT ON Movimentacoes " +
            "BEGIN SELECT RAISE(ABORT, 'Falha de teste'); END;");

        Assert.Throws<DbUpdateException>(() =>
            CriarServico(banco.DbContext).RegistrarSaida(peca.Id, 4m, banco.UsuarioId, null));

        banco.DbContext.ChangeTracker.Clear();
        Assert.Equal(10m, banco.DbContext.Pecas.Find(peca.Id)!.QuantidadeAtual);
        Assert.Empty(new MovimentacaoRepository(banco.DbContext).ListarPorPeca(peca.Id));
    }

    [Fact]
    public void ConsultarHistorico_SemFiltro_RetornaTodasDaMaisRecenteParaMaisAntiga()
    {
        using var banco = CriarBanco();
        var primeiraPeca = CriarPeca(banco.DbContext, 0m, 1m);
        var segundaPeca = CriarPeca(banco.DbContext, 0m, 1m);
        var datas = new[]
        {
            new DateTime(2026, 12, 1, 8, 0, 0),
            new DateTime(2026, 12, 1, 10, 0, 0),
            new DateTime(2026, 12, 1, 9, 0, 0)
        };
        CriarMovimentacao(banco.DbContext, primeiraPeca, banco.UsuarioId, datas[0]);
        CriarMovimentacao(banco.DbContext, segundaPeca, banco.UsuarioId, datas[1]);
        CriarMovimentacao(banco.DbContext, primeiraPeca, banco.UsuarioId, datas[2]);

        var historico = CriarServico(banco.DbContext).ConsultarHistorico();

        Assert.Equal(datas.OrderByDescending(data => data), historico.Select(movimentacao => movimentacao.DataHora));
        Assert.All(historico, movimentacao =>
        {
            Assert.NotNull(movimentacao.Peca);
            Assert.NotNull(movimentacao.Usuario);
        });
    }

    [Fact]
    public void ConsultarHistorico_ComFiltro_RetornaSomenteMovimentacoesDaPeca()
    {
        using var banco = CriarBanco();
        var pecaSelecionada = CriarPeca(banco.DbContext, 0m, 1m);
        var outraPeca = CriarPeca(banco.DbContext, 0m, 1m);
        CriarMovimentacao(banco.DbContext, pecaSelecionada, banco.UsuarioId, new DateTime(2026, 12, 1, 8, 0, 0));
        CriarMovimentacao(banco.DbContext, outraPeca, banco.UsuarioId, new DateTime(2026, 12, 1, 9, 0, 0));
        CriarMovimentacao(banco.DbContext, pecaSelecionada, banco.UsuarioId, new DateTime(2026, 12, 1, 10, 0, 0));

        var historico = CriarServico(banco.DbContext).ConsultarHistorico(pecaSelecionada.Id);

        Assert.Equal(2, historico.Count);
        Assert.All(historico, movimentacao => Assert.Equal(pecaSelecionada.Id, movimentacao.PecaId));
        Assert.True(historico[0].DataHora > historico[1].DataHora);
    }

    [Fact]
    public void ConsultarHistorico_PecaInativa_MantemMovimentacoesAcessiveis()
    {
        using var banco = CriarBanco();
        var peca = CriarPeca(banco.DbContext, 0m, 1m);
        var servico = CriarServico(banco.DbContext);
        servico.RegistrarEntrada(peca.Id, 1m, banco.UsuarioId, "Entrada inicial");
        servico.RegistrarSaida(peca.Id, 1m, banco.UsuarioId, "Saída final");
        peca.Desativar();
        new PecaRepository(banco.DbContext).Salvar(peca);

        var historico = servico.ConsultarHistorico(peca.Id);

        Assert.Equal(2, historico.Count);
        Assert.All(historico, movimentacao => Assert.Equal(peca.Id, movimentacao.PecaId));
    }

    [Fact]
    public void MovimentacaoRepositoryEServico_NaoExibemOperacoesDeEdicaoNemRemocao()
    {
        var metodosDeEscritaProibidos = new HashSet<string>(
            ["Editar", "Atualizar", "Excluir", "Remover", "Delete", "Remove"],
            StringComparer.OrdinalIgnoreCase);
        var tipos = new[]
        {
            typeof(IMovimentacaoRepository),
            typeof(MovimentacaoRepository),
            typeof(MovimentacaoService)
        };

        foreach (var tipo in tipos)
        {
            Assert.DoesNotContain(
                tipo.GetMethods(BindingFlags.Instance | BindingFlags.Public),
                metodo => metodosDeEscritaProibidos.Contains(metodo.Name));
        }
    }

    private static MovimentacaoService CriarServico(AppDbContext dbContext) =>
        new(
            new PecaRepository(dbContext),
            new MovimentacaoRepository(dbContext),
            new UsuarioRepository(dbContext),
            new TransacaoRepository(dbContext));

    private static Peca CriarPeca(
        AppDbContext dbContext,
        decimal saldo,
        decimal estoqueMinimo,
        decimal precoUnitario = 2.50m)
    {
        var categoria = new Categoria($"Geral {Guid.NewGuid()}");
        dbContext.Categorias.Add(categoria);
        dbContext.SaveChanges();

        var peca = new Peca(
            $"PEC-{Guid.NewGuid():N}",
            "Peça de teste",
            "un",
            estoqueMinimo,
            categoria.Id,
            precoUnitario);
        if (saldo > 0)
        {
            peca.Adicionar(saldo);
        }

        new PecaRepository(dbContext).Salvar(peca);
        return peca;
    }

    private static void CriarMovimentacao(
        AppDbContext dbContext,
        Peca peca,
        int usuarioId,
        DateTime dataHora)
    {
        var usuario = dbContext.Usuarios.Find(usuarioId)!;
        dbContext.Movimentacoes.Add(new Movimentacao(
            TipoMovimentacao.ENTRADA,
            1m,
            dataHora,
            null,
            peca,
            usuario));
        dbContext.SaveChanges();
    }

    private static BancoDeTeste CriarBanco()
    {
        var conexao = new SqliteConnection("Data Source=:memory:");
        conexao.Open();
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(conexao)
            .Options;
        var dbContext = new AppDbContext(opcoes);
        dbContext.Database.EnsureCreated();

        var usuario = new Usuario(
            "Responsável",
            "responsavel",
            "hash",
            PerfilUsuario.RESPONSAVEL_ESTOQUE);
        dbContext.Usuarios.Add(usuario);
        dbContext.SaveChanges();
        return new BancoDeTeste(conexao, dbContext, usuario.Id);
    }

    private sealed class BancoDeTeste(
        SqliteConnection conexao,
        AppDbContext dbContext,
        int usuarioId) : IDisposable
    {
        public AppDbContext DbContext { get; } = dbContext;
        public int UsuarioId { get; } = usuarioId;

        public void Dispose()
        {
            DbContext.Dispose();
            conexao.Dispose();
        }
    }
}
