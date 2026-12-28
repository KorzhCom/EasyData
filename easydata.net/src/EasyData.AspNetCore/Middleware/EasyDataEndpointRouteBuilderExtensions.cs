using System;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;

using EasyData.AspNetCore;
using EasyData.Services;

namespace Microsoft.AspNetCore.Builder
{
    /// <summary>Extension methods that map the EasyData API endpoints.</summary>
    public static class EasyDataEndpointRouteBuilderExtensions
    {
        /// <summary>Maps the EasyData API at the endpoint set in the options (<c>/api/easydata</c> by default).</summary>
        /// <param name="builder">The endpoint route builder.</param>
        /// <param name="optionsTuner">Sets up the <see cref="EasyDataOptions"/>.</param>
        /// <returns>The endpoint convention builder.</returns>
        /// <example><code>app.MapEasyData(options => {
        /// options.UseDbContext&lt;AppDbContext&gt;();
        /// });</code></example>
        public static IEndpointConventionBuilder MapEasyData(
            this IEndpointRouteBuilder builder, 
            Action<EasyDataOptions> optionsTuner = null)
        {
            return MapEasyData<EasyDataApiHandler>(builder, optionsTuner);
        }


        /// <summary>Maps the EasyData API with a custom API handler. Requests under the endpoint that the handler does not process get 404.</summary>
        /// <typeparam name="THandler">The API handler: <see cref="EasyDataApiHandler"/> or a class derived from it.</typeparam>
        /// <param name="builder">The endpoint route builder.</param>
        /// <param name="optionsTuner">Sets up the <see cref="EasyDataOptions"/>.</param>
        /// <returns>The endpoint convention builder.</returns>
        public static IEndpointConventionBuilder MapEasyData<THandler>(
            this IEndpointRouteBuilder builder, 
            Action<EasyDataOptions> optionsTuner = null) where THandler : EasyDataApiHandler
        {
            var options = new EasyDataOptions();
            optionsTuner?.Invoke(options);

            options.Endpoint = options.Endpoint.ToString().TrimEnd('/');

            var pattern = RoutePatternFactory.Parse(options.Endpoint + "/{**slug}");

            var app = builder.CreateApplicationBuilder();
            app.UseMiddleware<EasyDataMiddleware<THandler>>(options);

            // return 404 if the request was not processed by EasyDataMiddleware 
            // to prevent the exception on reaching the end of pipeline
            app.Run(context =>
            {
                context.Response.StatusCode = 404;
                return Task.CompletedTask;
            });

            return builder.Map(pattern, app.Build())
                          .WithDisplayName("EasyData API");
        }
    }
}
