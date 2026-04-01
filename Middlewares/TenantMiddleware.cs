public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ITenantContext tenantContext)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var tenantClaim = context.User.FindFirst("tenant_id")?.Value;

            if (string.IsNullOrWhiteSpace(tenantClaim))
                throw new UnauthorizedAccessException("Tenant missing in token.");

            // Optional header validation
            if (context.Request.Headers.TryGetValue("X-Tenant-ID", out var headerTenant))
            {
                if (!string.Equals(headerTenant, tenantClaim, StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Tenant mismatch.");
                    return;
                }
            }

            tenantContext.TenantId = tenantClaim;
        }

        await _next(context);
    }
}