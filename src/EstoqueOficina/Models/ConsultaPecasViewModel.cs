namespace EstoqueOficina.Models;

public class ConsultaPecasViewModel
{
    public string Busca { get; set; } = string.Empty;
    public List<Peca> Pecas { get; set; } = new();
}
