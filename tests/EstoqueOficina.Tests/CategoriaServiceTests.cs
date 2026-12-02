using EstoqueOficina.Data;
using EstoqueOficina.Repositories;
using EstoqueOficina.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EstoqueOficina.Tests;

public class CategoriaServiceTests
{
    [Fact]
    public void Cadastrar_NomeDuplicadoIgnorandoMaiusculas_BloqueiaCadastro()
    {
        using var conexao = new SqliteConnection("Data Source=:memory:");
        conexao.Open();
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(conexao)
            .Options;
        using var dbContext = new AppDbContext(opcoes);
        dbContext.Database.EnsureCreated();
        var servico = new CategoriaService(new CategoriaRepository(dbContext));
        servico.Cadastrar("Fluidos");

        var excecao = Assert.Throws<InvalidOperationException>(() =>
            servico.Cadastrar("fluidos"));

        Assert.Equal("Já existe uma categoria com este nome.", excecao.Message);
    }
}
