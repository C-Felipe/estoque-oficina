using EstoqueOficina.Models;
using EstoqueOficina.Repositories;
using EstoqueOficina.Services;
using Microsoft.AspNetCore.Identity;

namespace EstoqueOficina.Tests;

public class AutenticacaoServiceTests
{
    [Fact]
    public void Autenticar_SenhaCorreta_RetornaUsuario()
    {
        var (servico, usuario) = CriarServico("SenhaCorreta123!");

        var resultado = servico.Autenticar(usuario.Login, "SenhaCorreta123!");

        Assert.Same(usuario, resultado);
    }

    [Fact]
    public void Autenticar_SenhaErrada_NaoRetornaUsuario()
    {
        var (servico, usuario) = CriarServico("SenhaCorreta123!");

        var resultado = servico.Autenticar(usuario.Login, "senha-errada");

        Assert.Null(resultado);
    }

    private static (AutenticacaoService Servico, Usuario Usuario) CriarServico(string senha)
    {
        var passwordHasher = new PasswordHasher<Usuario>();
        var usuarioSemHash = new Usuario("Mecânico", "mecanico", string.Empty, PerfilUsuario.MECANICO);
        var hash = passwordHasher.HashPassword(usuarioSemHash, senha);
        var usuario = new Usuario("Mecânico", "mecanico", hash, PerfilUsuario.MECANICO);
        var repositorio = new UsuarioRepositoryFalso(usuario);

        return (new AutenticacaoService(repositorio, passwordHasher), usuario);
    }

    private sealed class UsuarioRepositoryFalso(Usuario usuario) : IUsuarioRepository
    {
        public Usuario? BuscarPorId(int id) => usuario.Id == id ? usuario : null;

        public Usuario? BuscarPorLogin(string login) =>
            usuario.Login == login ? usuario : null;
    }
}
