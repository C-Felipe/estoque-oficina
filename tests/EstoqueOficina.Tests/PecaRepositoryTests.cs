using EstoqueOficina.Data;
using EstoqueOficina.Models;
using EstoqueOficina.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EstoqueOficina.Tests;

public class PecaRepositoryTests
{
    [Fact]
    public void BuscarPorNome_TermoParcial_RetornaCorrespondencia()
    {
        using var banco = CriarBanco();
        AdicionarPeca(banco.DbContext, "AGUA-001", "Água destilada");

        var resultado = new PecaRepository(banco.DbContext).BuscarPorNome("destila");

        Assert.Single(resultado);
        Assert.Equal("AGUA-001", resultado[0].Codigo);
    }

    [Fact]
    public void BuscarPorNome_Codigo_RetornaPeca()
    {
        using var banco = CriarBanco();
        AdicionarPeca(banco.DbContext, "AGUA-001", "Água destilada");

        var resultado = new PecaRepository(banco.DbContext).BuscarPorNome("AGUA-001");

        Assert.Single(resultado);
        Assert.Equal("Água destilada", resultado[0].Nome);
    }

    [Fact]
    public void BuscarPorNome_IgnoraMaiusculasMinusculasEAcentos()
    {
        using var banco = CriarBanco();
        AdicionarPeca(banco.DbContext, "AGUA-001", "Água destilada");

        var resultado = new PecaRepository(banco.DbContext).BuscarPorNome("aGuA");

        Assert.Single(resultado);
        Assert.Equal("AGUA-001", resultado[0].Codigo);
    }

    [Fact]
    public void BuscarPorNome_NaoRetornaPecasInativas()
    {
        using var banco = CriarBanco();
        AdicionarPeca(banco.DbContext, "AGUA-001", "Água destilada");
        AdicionarPeca(banco.DbContext, "AGUA-002", "Água desmineralizada", inativa: true);

        var resultado = new PecaRepository(banco.DbContext).BuscarPorNome("Água");

        Assert.Single(resultado);
        Assert.Equal("AGUA-001", resultado[0].Codigo);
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

    private static void AdicionarPeca(AppDbContext dbContext, string codigo, string nome, bool inativa = false)
    {
        var categoria = dbContext.Categorias.SingleOrDefault(item => item.Nome == "Fluidos");
        if (categoria is null)
        {
            categoria = new Categoria("Fluidos");
            dbContext.Categorias.Add(categoria);
            dbContext.SaveChanges();
        }

        var peca = new Peca(codigo, nome, "L", 2m, categoria.Id);
        if (inativa)
        {
            peca.Desativar();
        }

        dbContext.Pecas.Add(peca);
        dbContext.SaveChanges();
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
