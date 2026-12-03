using EstoqueOficina.Data;
using EstoqueOficina.Models;
using EstoqueOficina.Repositories;
using EstoqueOficina.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EstoqueOficina.Tests;

public class PecaServiceTests
{
    [Fact]
    public void Cadastrar_CodigoDuplicado_BloqueiaCadastro()
    {
        using var banco = CriarBanco();
        var categoriaId = AdicionarCategoria(banco.DbContext);
        var repositorio = new PecaRepository(banco.DbContext);
        repositorio.Salvar(new Peca("PEC-001", "Peça existente", "un", 0m, categoriaId));
        var servico = new PecaService(repositorio);

        var excecao = Assert.Throws<InvalidOperationException>(() =>
            servico.Cadastrar(CriarDados(categoriaId, "PEC-001")));

        Assert.Equal("Já existe uma peça com este código", excecao.Message);
    }

    [Fact]
    public void Cadastrar_PecaNova_NasceSemEstoque()
    {
        using var banco = CriarBanco();
        var categoriaId = AdicionarCategoria(banco.DbContext);
        var servico = new PecaService(new PecaRepository(banco.DbContext));

        var peca = servico.Cadastrar(CriarDados(categoriaId));

        Assert.Equal(0m, peca.QuantidadeAtual);
        Assert.Equal(StatusPeca.SEM_ESTOQUE, peca.Status);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1.234)]
    public void Cadastrar_PrecoNegativoOuComMaisDeDuasCasas_Recusa(decimal precoUnitario)
    {
        using var banco = CriarBanco();
        var categoriaId = AdicionarCategoria(banco.DbContext);
        var dados = CriarDados(categoriaId);
        dados.PrecoUnitario = precoUnitario;
        var servico = new PecaService(new PecaRepository(banco.DbContext));

        Assert.Throws<ArgumentOutOfRangeException>(() => servico.Cadastrar(dados));
    }

    [Fact]
    public void Desativar_ComSaldoPositivo_BloqueiaOperacao()
    {
        using var banco = CriarBanco();
        var categoriaId = AdicionarCategoria(banco.DbContext);
        var peca = new Peca("PEC-001", "Peça com saldo", "un", 0m, categoriaId);
        peca.Adicionar(2m);
        var repositorio = new PecaRepository(banco.DbContext);
        repositorio.Salvar(peca);
        var servico = new PecaService(repositorio);

        var excecao = Assert.Throws<InvalidOperationException>(() =>
            servico.Desativar(peca.Id));

        Assert.Equal("A peça só pode ser desativada com saldo zero.", excecao.Message);
        Assert.Equal(StatusPeca.DISPONIVEL, servico.BuscarPorId(peca.Id)!.Status);
    }

    [Fact]
    public void Reativar_PecaInativa_RetornaParaSemEstoque()
    {
        using var banco = CriarBanco();
        var categoriaId = AdicionarCategoria(banco.DbContext);
        var peca = new Peca("PEC-001", "Peça inativa", "un", 0m, categoriaId);
        peca.Desativar();
        var repositorio = new PecaRepository(banco.DbContext);
        repositorio.Salvar(peca);
        var servico = new PecaService(repositorio);

        servico.Reativar(peca.Id);

        Assert.Equal(StatusPeca.SEM_ESTOQUE, servico.BuscarPorId(peca.Id)!.Status);
    }

    [Fact]
    public void Atualizar_EstoqueMinimo_RecalculaStatusSemAlterarCodigoOuSaldo()
    {
        using var banco = CriarBanco();
        var categoriaId = AdicionarCategoria(banco.DbContext);
        var peca = new Peca("PEC-001", "Peça inicial", "un", 2m, categoriaId);
        peca.Adicionar(3m);
        var repositorio = new PecaRepository(banco.DbContext);
        repositorio.Salvar(peca);
        var servico = new PecaService(repositorio);
        var dados = CriarDados(categoriaId, "CODIGO-IGNORADO");
        dados.Nome = "Peça atualizada";
        dados.EstoqueMinimo = 3m;
        dados.PrecoUnitario = 3.45m;

        var atualizada = servico.Atualizar(peca.Id, dados);

        Assert.Equal("PEC-001", atualizada.Codigo);
        Assert.Equal(3m, atualizada.QuantidadeAtual);
        Assert.Equal(3.45m, atualizada.PrecoUnitario);
        Assert.Equal(StatusPeca.ESTOQUE_BAIXO, atualizada.Status);
    }

    private static PecaDTO CriarDados(int categoriaId, string codigo = "PEC-002") =>
        new()
        {
            Codigo = codigo,
            Nome = "Peça de teste",
            UnidadeMedida = "un",
            EstoqueMinimo = 1m,
            PrecoUnitario = 0m,
            CategoriaId = categoriaId
        };

    private static int AdicionarCategoria(AppDbContext dbContext)
    {
        var categoria = new Categoria("Geral");
        dbContext.Categorias.Add(categoria);
        dbContext.SaveChanges();
        return categoria.Id;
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

        return new BancoDeTeste(conexao, dbContext);
    }

    private sealed class BancoDeTeste(SqliteConnection conexao, AppDbContext dbContext) : IDisposable
    {
        public AppDbContext DbContext { get; } = dbContext;

        public void Dispose()
        {
            DbContext.Dispose();
            conexao.Dispose();
        }
    }
}
