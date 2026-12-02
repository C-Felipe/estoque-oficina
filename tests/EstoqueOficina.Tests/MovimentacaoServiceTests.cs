using EstoqueOficina.Data;
using EstoqueOficina.Models;
using EstoqueOficina.Repositories;
using EstoqueOficina.Services;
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
        Assert.Equal(StatusPeca.DISPONIVEL, resultado.Movimentacao.Peca.Status);
        Assert.False(resultado.AlertaEstoqueBaixo);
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

    private static MovimentacaoService CriarServico(AppDbContext dbContext) =>
        new(
            new PecaRepository(dbContext),
            new MovimentacaoRepository(dbContext),
            new UsuarioRepository(dbContext),
            new TransacaoRepository(dbContext));

    private static Peca CriarPeca(AppDbContext dbContext, decimal saldo, decimal estoqueMinimo)
    {
        var categoria = new Categoria("Geral");
        dbContext.Categorias.Add(categoria);
        dbContext.SaveChanges();

        var peca = new Peca("PEC-001", "Peça de teste", "un", estoqueMinimo, categoria.Id);
        if (saldo > 0)
        {
            peca.Adicionar(saldo);
        }

        new PecaRepository(dbContext).Salvar(peca);
        return peca;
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
