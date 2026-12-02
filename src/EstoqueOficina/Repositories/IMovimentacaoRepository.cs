using EstoqueOficina.Models;

namespace EstoqueOficina.Repositories;

public interface IMovimentacaoRepository
{
    void Salvar(Movimentacao movimentacao);
    List<Movimentacao> ListarPorPeca(int pecaId);
    List<Movimentacao> ListarTodas();
}
