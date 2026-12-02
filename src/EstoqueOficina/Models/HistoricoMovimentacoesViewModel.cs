namespace EstoqueOficina.Models;

public class HistoricoMovimentacoesViewModel
{
    public int? PecaId { get; set; }
    public List<Peca> Pecas { get; set; } = new();
    public List<Movimentacao> Movimentacoes { get; set; } = new();
}
