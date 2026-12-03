using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EstoqueOficina.ModelBinding;

public sealed class PrecoUnitarioModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var valorRecebido = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valorRecebido == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valorRecebido);
        var texto = valorRecebido.FirstValue;
        if (string.IsNullOrWhiteSpace(texto))
        {
            bindingContext.Result = ModelBindingResult.Success(null);
            return Task.CompletedTask;
        }

        if (TentarConverter(texto, out var preco))
        {
            bindingContext.Result = ModelBindingResult.Success(preco);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(
                bindingContext.ModelName,
                "Informe um preço válido usando até duas casas decimais.");
        }

        return Task.CompletedTask;
    }

    public static bool TentarConverter(string texto, out decimal preco)
    {
        var cultura = texto.Contains(',') ? CultureInfo.GetCultureInfo("pt-BR") : CultureInfo.InvariantCulture;
        return decimal.TryParse(texto, NumberStyles.Number, cultura, out preco);
    }
}
