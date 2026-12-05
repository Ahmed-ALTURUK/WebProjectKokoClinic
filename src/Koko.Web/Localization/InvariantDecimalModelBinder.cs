using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Koko.Web.Localization;

// Reads decimal numbers (such as Kilo, Ucret) with the invariant culture ("12.5"),
// so binding works the same in tr, en and ar. HTML <input type="number"> always sends "12.5".
public class InvariantDecimalModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);
        var text = valueResult.FirstValue;
        var messages = bindingContext.ModelMetadata.ModelBindingMessageProvider;

        if (string.IsNullOrWhiteSpace(text))
        {
            if (bindingContext.ModelType == typeof(decimal?))
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(
                    bindingContext.ModelName, messages.ValueMustNotBeNullAccessor(text ?? string.Empty));
            }
            return Task.CompletedTask;
        }

        // Accept a comma too ("12,5"), then parse with the invariant culture.
        var normalized = text.Trim().Replace(',', '.');
        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
        {
            bindingContext.Result = ModelBindingResult.Success(number);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(
                bindingContext.ModelName, messages.AttemptedValueIsInvalidAccessor(text, bindingContext.ModelName));
        }

        return Task.CompletedTask;
    }
}

public class InvariantDecimalModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var type = context.Metadata.ModelType;
        return type == typeof(decimal) || type == typeof(decimal?)
            ? new InvariantDecimalModelBinder()
            : null;
    }
}
