using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MonthlyBudget.Web.Infrastructure;

public class FlexibleDecimalModelBuilder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var name = bindingContext.ModelName;
        var valueResult = bindingContext.ValueProvider.GetValue(name);
        if (valueResult == ValueProviderResult.None)
            return Task.CompletedTask;

        bindingContext.ModelState.SetModelValue(name, valueResult);
        var raw = valueResult.FirstValue?.Trim();
        if (string.IsNullOrEmpty(raw))
            return Task.CompletedTask;      //camp gol: decide validare

        var normalized = raw.Replace(" ", "").Replace(',', '.');

        if (decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
        {
            bindingContext.Result = ModelBindingResult.Success(value);
        }
        else
        {
            bindingContext.ModelState.AddModelError(name, "Sumă invalidă. Exemplu: 12,50");
        }
        return Task.CompletedTask;
    }
}

public class FlexibleDecimalModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
        => context.Metadata.UnderlyingOrModelType == typeof(decimal)
        ? new FlexibleDecimalModelBuilder() : null;
}