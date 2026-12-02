using System.ComponentModel.DataAnnotations;

namespace EstoqueOficina.Models;

public class PecaDTO
{
    [Required(ErrorMessage = "O código é obrigatório.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome da peça é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A unidade de medida é obrigatória.")]
    public string UnidadeMedida { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o estoque mínimo.")]
    [Range(typeof(decimal), "0", "79228162514264337593543950335",
        ErrorMessage = "O estoque mínimo deve ser maior ou igual a zero.")]
    public decimal? EstoqueMinimo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria válida.")]
    public int CategoriaId { get; set; }
}
