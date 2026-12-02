using Microsoft.AspNetCore.Identity;

namespace EstoqueOficina.Models;

public class Usuario
{
    private Usuario()
    {
    }

    public Usuario(string nome, string login, string senhaHash, PerfilUsuario perfil)
    {
        Nome = nome;
        Login = login;
        SenhaHash = senhaHash;
        Perfil = perfil;
    }

    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Login { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public PerfilUsuario Perfil { get; private set; }
    public ICollection<Movimentacao> Movimentacoes { get; private set; } = new List<Movimentacao>();

    public bool Autenticar(string login, string senha)
    {
        if (Login != login)
        {
            return false;
        }

        var passwordHasher = new PasswordHasher<Usuario>();
        return passwordHasher.VerifyHashedPassword(this, SenhaHash, senha) != PasswordVerificationResult.Failed;
    }

    public PerfilUsuario GetPerfil() => Perfil;
}
