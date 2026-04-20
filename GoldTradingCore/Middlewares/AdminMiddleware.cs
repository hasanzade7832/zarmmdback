using StockApiGTC.Attributes;

namespace StockApiGTC.Middlewares
{
    public class AdminMiddleware
    {
        private readonly RequestDelegate _next;

        public AdminMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            if (endpoint?.Metadata.GetMetadata<AdminOnly>() != null)
            {
                // The route has the [AdminOnly] attribute, check if the user is an admin
                var suka = context.User.Identity?.IsAuthenticated;
                var suka2 = context.User.IsInRole("Admin");
                var suka3 = context.User.Claims;
                if (context.User.Identity?.IsAuthenticated != true || !context.User.IsInRole("Admin"))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("You are not authorized to access this resource.");
                    return;
                }
            }

            await _next(context);
        }
    }
}
