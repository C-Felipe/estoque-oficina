namespace EstoqueOficina.Models;

public class Categoria
{
    private Categoria()
    {
    }

    public Categoria(string nome)
    {
        Nome = nome;
    }

    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public ICollection<Peca> Pecas { get; private set; } = new List<Peca>();
}
