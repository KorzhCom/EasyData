using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using EasyData.Services;
using EasyData.AspNetCore;

namespace Microsoft.AspNetCore.Builder
{
    /// <summary>Extension methods that add the EasyData middleware to the request pipeline.</summary>
    public static class EasyDataApplicationBuilderExtensions
    {

        /// <summary>Adds the EasyData middleware, which handles the EasyData API requests at the endpoint set in the options (<c>/api/easydata</c> by default). With endpoint routing, use <c>MapEasyData</c> instead.</summary>
        /// <param name="app">The application builder.</param>
        /// <param name="optionsTuner">Sets up the <see cref="EasyDataOptions"/>.</param>
        /// <returns>The application builder.</returns>
        public static IApplicationBuilder UseEasyData(this IApplicationBuilder app, Action<EasyDataOptions> optionsTuner = null)
        {
            return UseEasyData<EasyDataApiHandler>(app, optionsTuner);
        }

        /// <summary>Adds the EasyData middleware with a custom API handler.</summary>
        /// <typeparam name="THandler">The API handler: <see cref="EasyDataApiHandler"/> or a class derived from it.</typeparam>
        /// <param name="app">The application builder.</param>
        /// <param name="optionsTuner">Sets up the <see cref="EasyDataOptions"/>.</param>
        /// <returns>The application builder.</returns>
        public static IApplicationBuilder UseEasyData<THandler>(this IApplicationBuilder app, Action<EasyDataOptions> optionsTuner = null) where THandler : EasyDataApiHandler
        {
            var options = new EasyDataOptions();
            optionsTuner?.Invoke(options);
            return app.UseMiddleware<EasyDataMiddleware<THandler>>(options);
        }
    }
}
