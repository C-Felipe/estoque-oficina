using EstoqueOficina.Models;

namespace EstoqueOficina.Repositories;

public interface IUsuarioRepository
{
    Usuario? BuscarPorId(int id);
    Usuario? BuscarPorLogin(string login);
}
