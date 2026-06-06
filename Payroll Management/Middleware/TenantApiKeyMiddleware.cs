using Microsoft.EntityFrameworkCore;
using Payroll_Management;

namespace Payroll_Management.Middleware
{
    public class TenantApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private const string API_KEY_HEADER_NAME = "X-Api-Key";

        public TenantApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
        {
            // 1. Check if the API key header exists
            if (!context.Request.Headers.TryGetValue(API_KEY_HEADER_NAME, out var extractedApiKey))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("API Key was not provided.");
                return;
            }

            // 2. Look up the Tenant in SQL Server
            var tenant = await dbContext.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.ApiKey == extractedApiKey.ToString() && t.IsActive);

            if (tenant == null)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized client. Invalid or inactive API Key.");
                return;
            }

            // 3. Store the resolved TenantId safely in the current request context
            context.Items["TenantId"] = tenant.TenantId;

            // 4. Continue to the Controller
            await _next(context);
        }
    }
}
