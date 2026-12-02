namespace EstoqueOficina.Models;

public class Movimentacao
{
    private Movimentacao()
    {
    }

    public Movimentacao(
        TipoMovimentacao tipo,
        decimal quantidade,
        DateTime dataHora,
        string? observacao,
        Peca peca,
        Usuario usuario)
    {
        if (quantidade <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade da movimentação deve ser maior que zero.");
        }

        // RN08
        if (peca.Status == StatusPeca.INATIVA)
        {
            throw new InvalidOperationException("Peças inativas não recebem movimentações.");
        }

        Tipo = tipo;
        Quantidade = quantidade;
        DataHora = dataHora;
        Observacao = observacao;
        Peca = peca;
        Usuario = usuario;
    }

    public int Id { get; private set; }
    public TipoMovimentacao Tipo { get; private set; }
    public decimal Quantidade { get; private set; }
    public DateTime DataHora { get; private set; }
    public string? Observacao { get; private set; }
    public int PecaId { get; private set; }
    public Peca Peca { get; private set; } = null!;
    public int UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;
}
