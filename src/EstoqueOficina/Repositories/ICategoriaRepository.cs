using EstoqueOficina.Models;

namespace EstoqueOficina.Repositories;

public interface ICategoriaRepository
{
    void Salvar(Categoria categoria);
    Categoria? BuscarPorId(int id);
    List<Categoria> BuscarTodas();
}
