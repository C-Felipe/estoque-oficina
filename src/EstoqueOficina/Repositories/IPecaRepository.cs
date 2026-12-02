using EstoqueOficina.Models;

namespace EstoqueOficina.Repositories;

public interface IPecaRepository
{
    void Salvar(Peca peca);
    Peca? BuscarPorId(int id);
    List<Peca> BuscarPorNome(string nome);
    List<Peca> ListarTodas();
    bool CodigoExiste(string codigo);
}
