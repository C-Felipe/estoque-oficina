namespace EstoqueOficina.Models;

public class Peca
{
    private Peca()
    {
    }

    public Peca(
        string codigo,
        string nome,
        string unidadeMedida,
        decimal estoqueMinimo,
        int categoriaId,
        decimal precoUnitario = 0m)
    {
        Codigo = codigo;
        Nome = nome;
        UnidadeMedida = unidadeMedida;
        EstoqueMinimo = estoqueMinimo;
        CategoriaId = categoriaId;
        Status = StatusPeca.SEM_ESTOQUE;
        AtualizarPrecoUnitario(precoUnitario);
    }

    public int Id { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string UnidadeMedida { get; set; } = string.Empty;
    public decimal QuantidadeAtual { get; private set; }
    public decimal EstoqueMinimo { get; set; }
    public decimal PrecoUnitario { get; private set; }
    public StatusPeca Status { get; private set; }
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
    public ICollection<Movimentacao> Movimentacoes { get; private set; } = new List<Movimentacao>();

    public bool PossuiSaldo(decimal quantidade) => QuantidadeAtual >= quantidade;

    public void AtualizarPrecoUnitario(decimal precoUnitario)
    {
        // RN11
        if (precoUnitario < 0 || decimal.Round(precoUnitario, 2) != precoUnitario)
        {
            throw new ArgumentOutOfRangeException(
                nameof(precoUnitario),
                "O preço unitário deve ser não negativo e ter no máximo duas casas decimais.");
        }

        PrecoUnitario = precoUnitario;
    }

    public void Adicionar(decimal quantidade)
    {
        ValidarPecaAtiva();

        // RN02
        if (quantidade <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade de entrada deve ser maior que zero.");
        }

        // RN03
        QuantidadeAtual += quantidade;
        AtualizarStatus();
    }

    public void Retirar(decimal quantidade)
    {
        ValidarPecaAtiva();

        if (quantidade <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade de saída deve ser maior que zero.");
        }

        // RN01
        if (!PossuiSaldo(quantidade))
        {
            throw new InvalidOperationException("Saldo insuficiente");
        }

        // RN03
        QuantidadeAtual -= quantidade;
        AtualizarStatus();
    }

    // RN05: saldo zero também está no mínimo; o status Sem Estoque é preservado em AtualizarStatus.
    public bool EstaAbaixoDoMinimo() => QuantidadeAtual <= EstoqueMinimo;

    public void AtualizarStatus()
    {
        if (Status == StatusPeca.INATIVA)
        {
            return;
        }

        // RN10
        Status = QuantidadeAtual == 0
            ? StatusPeca.SEM_ESTOQUE
            : EstaAbaixoDoMinimo()
                ? StatusPeca.ESTOQUE_BAIXO
                : StatusPeca.DISPONIVEL;
    }

    public void Desativar()
    {
        if (QuantidadeAtual != 0)
        {
            throw new InvalidOperationException("A peça só pode ser desativada com saldo zero.");
        }

        Status = StatusPeca.INATIVA;
    }

    public void Reativar()
    {
        if (Status != StatusPeca.INATIVA)
        {
            return;
        }

        Status = StatusPeca.SEM_ESTOQUE;
    }

    private void ValidarPecaAtiva()
    {
        if (Status == StatusPeca.INATIVA)
        {
            throw new InvalidOperationException("Peças inativas não recebem movimentações.");
        }
    }
}
