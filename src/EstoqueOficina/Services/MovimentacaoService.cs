using EstoqueOficina.Models;
using EstoqueOficina.Repositories;

namespace EstoqueOficina.Services;

public class MovimentacaoService(
    IPecaRepository pecaRepository,
    IMovimentacaoRepository movimentacaoRepository,
    IUsuarioRepository usuarioRepository,
    ITransacaoRepository transacaoRepository)
{
    public List<Peca> ListarPecasDisponiveis() =>
        pecaRepository.BuscarPorNome(string.Empty);

    public List<Movimentacao> ConsultarHistorico(int? pecaId = null) =>
        pecaId.HasValue
            ? movimentacaoRepository.ListarPorPeca(pecaId.Value)
            : movimentacaoRepository.ListarTodas();

    public ResultadoMovimentacao RegistrarEntrada(
        int pecaId,
        decimal quantidade,
        int usuarioId,
        string? observacao,
        decimal? precoUnitarioCompra = null) =>
        transacaoRepository.Executar(() =>
        {
            var peca = BuscarPecaAtiva(pecaId);
            if (precoUnitarioCompra.HasValue)
            {
                peca.AtualizarPrecoUnitario(precoUnitarioCompra.Value);
            }

            peca.Adicionar(quantidade); // RN02, RN03
            peca.AtualizarStatus(); // RN10
            pecaRepository.Salvar(peca);

            var usuario = usuarioRepository.BuscarPorId(usuarioId)
                ?? throw new InvalidOperationException("Usuário responsável não encontrado.");
            // RN04
            var movimentacao = new Movimentacao(
                TipoMovimentacao.ENTRADA,
                quantidade,
                DateTime.Now,
                observacao,
                peca,
                usuario);
            movimentacaoRepository.Salvar(movimentacao);

            // RN05: estoque zero também precisa ser sinalizado; RN10 mantém o status Sem Estoque.
            return new ResultadoMovimentacao(movimentacao, peca.EstaAbaixoDoMinimo());
        });

    public ResultadoMovimentacao RegistrarSaida(int pecaId, decimal quantidade, int usuarioId, string? observacao) =>
        transacaoRepository.Executar(() =>
        {
            var peca = BuscarPecaAtiva(pecaId);
            // RN01
            if (!peca.PossuiSaldo(quantidade))
            {
                throw new InvalidOperationException("Saldo insuficiente");
            }

            peca.Retirar(quantidade); // RN02, RN03
            peca.AtualizarStatus(); // RN10
            pecaRepository.Salvar(peca);

            var usuario = usuarioRepository.BuscarPorId(usuarioId)
                ?? throw new InvalidOperationException("Usuário responsável não encontrado.");
            // RN04
            var movimentacao = new Movimentacao(
                TipoMovimentacao.SAIDA,
                quantidade,
                DateTime.Now,
                observacao,
                peca,
                usuario);
            movimentacaoRepository.Salvar(movimentacao);

            // RN05: estoque zero também precisa ser sinalizado; RN10 mantém o status Sem Estoque.
            return new ResultadoMovimentacao(movimentacao, peca.EstaAbaixoDoMinimo());
        });

    private Peca BuscarPecaAtiva(int pecaId)
    {
        var peca = pecaRepository.BuscarPorId(pecaId);
        if (peca is null || peca.Status == StatusPeca.INATIVA)
        {
            throw new InvalidOperationException("Peça não encontrada");
        }

        return peca;
    }
}
