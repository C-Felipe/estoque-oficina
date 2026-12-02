using EstoqueOficina.Data;
using EstoqueOficina.Models;

namespace EstoqueOficina.Repositories;

public class UsuarioRepository(AppDbContext dbContext) : IUsuarioRepository
{
    public Usuario? BuscarPorId(int id) =>
        dbContext.Usuarios.Find(id);

    public Usuario? BuscarPorLogin(string login) =>
        dbContext.Usuarios.SingleOrDefault(usuario => usuario.Login == login);
}
