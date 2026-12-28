using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.Helper.ModelBinders
{
    #region Model Binder
    public class HtmlEncodeModelBinder : IModelBinder
    {
        private readonly IModelBinder _fallbackBinder;

        public HtmlEncodeModelBinder(IModelBinder fallbackBinder)
        {
            if (fallbackBinder == null)
                throw new ArgumentNullException(nameof(fallbackBinder));

            _fallbackBinder = fallbackBinder;
        }

        public Task BindModelAsync(ModelBindingContext bindingContext)
        {

            if (bindingContext == null)
                throw new ArgumentNullException(nameof(bindingContext));

            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (valueProviderResult == ValueProviderResult.None)
            {
                return _fallbackBinder.BindModelAsync(bindingContext);
            }

            var valueAsString = valueProviderResult.FirstValue;

            if (string.IsNullOrEmpty(valueAsString))
            {
                return _fallbackBinder.BindModelAsync(bindingContext);
            }

            var scriptIndex = valueAsString.IndexOf("<script");
            var javascriptIndex = valueAsString.IndexOf("javascript");
            if ((scriptIndex >= 0 || javascriptIndex >= 0) && bindingContext.FieldName != "Content")
            {
                throw new ArgumentNullException(nameof(bindingContext.FieldName));
            }

            var result = valueAsString;

            bindingContext.Result = ModelBindingResult.Success(result);

            return Task.CompletedTask;
        }
    }
    #endregion

    #region Provider
    public class HtmlEncodeModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (!context.Metadata.IsComplexType && context.Metadata.ModelType == typeof(string))
            {
                var loggerFactory = context.Services.GetRequiredService<ILoggerFactory>();
                return new HtmlEncodeModelBinder(new SimpleTypeModelBinder(context.Metadata.ModelType, loggerFactory: loggerFactory));
            }

            return null;
        }
    }
    #endregion
}
