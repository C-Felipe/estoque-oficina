using System.ComponentModel.DataAnnotations;
using System.Globalization;
using EstoqueOficina.Models;
using EstoqueOficina.ModelBinding;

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

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.234)]
    public void Validar_PrecoNegativoOuComMaisDeDuasCasas_RetornaErro(decimal precoUnitario)
    {
        var dados = new PecaDTO
        {
            Codigo = "PEC-001",
            Nome = "Peça de teste",
            UnidadeMedida = "un",
            EstoqueMinimo = 0m,
            PrecoUnitario = precoUnitario,
            CategoriaId = 1
        };
        var erros = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dados,
            new ValidationContext(dados),
            erros,
            validateAllProperties: true);

        Assert.False(valido);
        Assert.Contains(erros, erro => erro.MemberNames.Contains(nameof(PecaDTO.PrecoUnitario)));
    }

    [Theory]
    [InlineData("12,50", "12.50")]
    [InlineData("1.234,56", "1234.56")]
    public void ConverterPreco_AceitaFormatoPtBr(string entrada, string esperado)
    {
        var convertido = PrecoUnitarioModelBinder.TentarConverter(entrada, out var preco);

        Assert.True(convertido);
        Assert.Equal(decimal.Parse(esperado, CultureInfo.InvariantCulture), preco);
    }
}
