using EstoqueOficina.Models;
using EstoqueOficina.Repositories;
using Microsoft.AspNetCore.Identity;

namespace EstoqueOficina.Services;

public class AutenticacaoService(
    IUsuarioRepository usuarioRepository,
    IPasswordHasher<Usuario> passwordHasher)
{
    public Usuario? Autenticar(string login, string senha)
    {
        var usuario = usuarioRepository.BuscarPorLogin(login);
        if (usuario is null)
        {
            return null;
        }

        var resultado = passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha);
        return resultado == PasswordVerificationResult.Failed ? null : usuario;
    }
}
