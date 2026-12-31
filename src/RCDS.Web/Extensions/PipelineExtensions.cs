using RCDS.Web.Authentication.Extensions;
using RCDS.Web.ErrorHandling;

namespace RCDS.Web.Extensions;

/// <summary>
/// Provides extension methods to configure the application's middleware pipeline
/// with a predefined, order-sensitive sequence suitable for this template.
/// </summary>
public static class PipelineExtensions
{
    /// <summary>
    /// Configures the middleware pipeline for the specified <see cref="WebApplication"/>.
    /// The ordering includes forwarded headers, request logging, exception handling,
    /// security headers, HTTPS redirection, static files, routing, rate limiting, and
    /// (optionally) authentication/authorization and endpoint mapping.
    /// </summary>
    /// <param name="app">The <see cref="WebApplication"/> to configure.</param>
    /// <returns>The same <see cref="WebApplication"/> instance for chaining.</returns>
    public static WebApplication UseApplicationPipeline(this WebApplication app)
    {
        // Keep this sequence aligned with ADR-0002 and the middleware documentation.
        // Move order-sensitive middleware only after reviewing the documented invariants.

        // 1. Proxy/load balancer correction must happen early.
        if (PublicLaboratory.Enabled)
        {
            PublicLaboratory.Configure(app);
        }
        else
        {
            app.UseApplicationForwardedHeaders();
        }

        // 2. Structured request logging should see corrected scheme, host, and client IP.
        bool trial = app.Configuration.GetValue<bool>("RCDS:LaboratoryTrial");
        if (!trial)
        {
            app.UseApplicationRequestLogging();
        }

        // 3. Centralized exception and status-code handling. This is the single registration: it adds the
        //    developer exception page or the production exception handler and HSTS (UseApplicationHsts, outside
        //    development), then branches status-code handling between Problem Details responses and the
        //    re-executed browser error page.
        app.UseProblemDetails();

        // 4. Optional security response headers.
        app.UseApplicationSecurityHeaders();

        if (trial)
        {
            app.Use(LaboratoryTrialAsync);
        }

        // App Service HTTPS Only redirects before TLS termination for the public package.
        if (!PublicLaboratory.Enabled)
        {
            app.UseHttpsRedirection();
        }

        // 6. Static files before routing if using MVC/Razor UI.
        app.UseStaticFiles();

        // 7. Routing.
        app.UseRouting();

        // CORS is intentionally not enabled by default in the template. If your app needs cross-origin
        // access, register an explicit policy with AddCors and insert UseCors between routing and auth.

        // 8. Rate limiting after routing when endpoint-specific policies are used.
        app.UseRateLimiter();

        // 9. Authentication and authorization.
        app.UseApplicationAuthentication();
        app.UseAuthorization();

        // 10. Endpoint mapping.
        app.MapControllers();
        app.MapRazorPages();

        return app;
    }

    private static Task LaboratoryTrialAsync(HttpContext context, RequestDelegate next)
    {
        HttpRequest request = context.Request;
        context.Response.Headers.CacheControl = "no-store";
        bool allowedMethod = HttpMethods.IsGet(request.Method) ||
            (PublicLaboratory.Enabled && HttpMethods.IsHead(request.Method));
        bool allowedPath = request.Path.Value is "/Laboratory/Rcds007" or "/css/laboratory.css" or "/health/live" or "/health/ready" ||
            (PublicLaboratory.Enabled && PublicLaboratory.IsExplorerPath(request.Path.Value));
        if (!allowedMethod || !allowedPath)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
        }
        else if (request.QueryString.Value?.Length > 256)
        {
            context.Response.StatusCode = StatusCodes.Status414UriTooLong;
        }
        else if (context.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpRequestBodyDetectionFeature>()?.CanHaveBody == true ||
            request.ContentLength > 0 || request.Headers.ContainsKey("Transfer-Encoding"))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
        }
        else
        {
            return next(context);
        }

        context.Response.ContentLength = 0;
        return Task.CompletedTask;
    }
}
