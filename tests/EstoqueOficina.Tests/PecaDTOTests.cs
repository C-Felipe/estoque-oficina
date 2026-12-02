using System.ComponentModel.DataAnnotations;
using EstoqueOficina.Models;

namespace EstoqueOficina.Tests;

public class PecaDTOTests
{
    [Fact]
    public void Validar_CamposObrigatoriosAusentes_RetornaErrosEmPortugues()
    {
        var dados = new PecaDTO();
        var erros = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dados,
            new ValidationContext(dados),
            erros,
            validateAllProperties: true);

        Assert.False(valido);
        Assert.Contains(erros, erro => erro.ErrorMessage == "O código é obrigatório.");
        Assert.Contains(erros, erro => erro.ErrorMessage == "Informe o estoque mínimo.");
    }

    [Fact]
    public void Validar_EstoqueMinimoNegativo_RetornaErro()
    {
        var dados = new PecaDTO
        {
            Codigo = "PEC-001",
            Nome = "Peça de teste",
            UnidadeMedida = "un",
            EstoqueMinimo = -1m,
            CategoriaId = 1
        };
        var erros = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dados,
            new ValidationContext(dados),
            erros,
            validateAllProperties: true);

        Assert.False(valido);
        Assert.Contains(erros, erro => erro.ErrorMessage == "O estoque mínimo deve ser maior ou igual a zero.");
    }
}
