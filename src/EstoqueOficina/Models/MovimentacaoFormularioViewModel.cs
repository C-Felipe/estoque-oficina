namespace EstoqueOficina.Models;

public class MovimentacaoFormularioViewModel
{
    public int PecaId { get; set; }
    public string? Quantidade { get; set; }
    public string? Observacao { get; set; }
    public List<Peca> Pecas { get; set; } = [];
    public string? MensagemSucesso { get; set; }
    public bool AlertaEstoqueBaixo { get; set; }
}
