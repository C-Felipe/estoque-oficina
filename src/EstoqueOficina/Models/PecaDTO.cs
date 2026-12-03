using System.ComponentModel.DataAnnotations;
using EstoqueOficina.ModelBinding;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueOficina.Models;

public class PecaDTO : IValidatableObject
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

    [Required(ErrorMessage = "Informe o preço unitário.")]
    [ModelBinder(BinderType = typeof(PrecoUnitarioModelBinder))]
    public decimal? PrecoUnitario { get; set; } = 0m;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria válida.")]
    public int CategoriaId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PrecoUnitario is decimal preco
            && (preco < 0 || decimal.Round(preco, 2) != preco))
        {
            yield return new ValidationResult(
                "O preço unitário deve ser não negativo e ter no máximo duas casas decimais.",
                [nameof(PrecoUnitario)]);
        }
    }
}
