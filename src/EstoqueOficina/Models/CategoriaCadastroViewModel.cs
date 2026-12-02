using System.ComponentModel.DataAnnotations;

namespace EstoqueOficina.Models;

public class CategoriaCadastroViewModel
{
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    public List<Categoria> Categorias { get; set; } = new();
}
