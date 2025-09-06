using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace DotNetCoreFundamentals
{
    public class CustomLogger
    {
        private RequestDelegate _next;

        public CustomLogger(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext context)
        {
            var title = context.Request.Query["title"];
            return _next(context);
        }

    }

    public static class CustomLoggerExtension
    {
        public static IApplicationBuilder  UseCustomLogger(this IApplicationBuilder applicationBuilder)
        {
            return applicationBuilder.UseMiddleware<CustomLogger>();
        }
    }



}
