using EstoqueOficina.Models;
using EstoqueOficina.Repositories;

namespace EstoqueOficina.Services;

public class PecaService(IPecaRepository pecaRepository)
{
    public List<Peca> BuscarPorNome(string nome) =>
        pecaRepository.BuscarPorNome(nome);

    public decimal ConsultarSaldo(int id)
    {
        var peca = pecaRepository.BuscarPorId(id);
        if (peca is null)
        {
            throw new KeyNotFoundException("Peça não encontrada.");
        }

        return peca.QuantidadeAtual;
    }
}
