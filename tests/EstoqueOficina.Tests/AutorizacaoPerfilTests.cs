using System.Security.Claims;
using EstoqueOficina.Controllers;
using EstoqueOficina.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace EstoqueOficina.Tests;

public class AutorizacaoPerfilTests
{
    [Fact]
    public async Task SomenteResponsavel_MecanicoNegadoEResponsavelAutorizado()
    {
        var servicos = new ServiceCollection();
        servicos.AddLogging();
        servicos.AddAuthorization(opcoes =>
            opcoes.AddPolicy("SomenteResponsavel", politica =>
                politica.RequireRole(PerfilUsuario.RESPONSAVEL_ESTOQUE.ToString())));
        await using var provedor = servicos.BuildServiceProvider();

        var autorizacao = provedor.GetRequiredService<IAuthorizationService>();
        var atributo = typeof(MovimentacaoController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .Single();
        var nomePolitica = atributo.Policy
            ?? throw new InvalidOperationException("A política de autorização não foi definida.");

        Assert.Equal("SomenteResponsavel", nomePolitica);
        Assert.False((await autorizacao.AuthorizeAsync(
            CriarUsuario(PerfilUsuario.MECANICO),
            resource: null,
            nomePolitica)).Succeeded);
        Assert.True((await autorizacao.AuthorizeAsync(
            CriarUsuario(PerfilUsuario.RESPONSAVEL_ESTOQUE),
            resource: null,
            nomePolitica)).Succeeded);
    }

    private static ClaimsPrincipal CriarUsuario(PerfilUsuario perfil) =>
        new(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, perfil.ToString())],
            authenticationType: "Teste"));
}
