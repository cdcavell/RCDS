namespace RCDS.Web.Extensions;

/// <summary>Public Azure F1 package only. Ordinary builds retain the local and restricted pipelines.</summary>
internal static class PublicLaboratory
{
#if PUBLIC_LABORATORY
    internal static bool Enabled => true;
#else
    internal static bool Enabled => false;
#endif

    internal static void Configure(WebApplication app)
    {
        IConfiguration config = app.Configuration;
        if (!app.Environment.IsProduction() ||
            !config.GetValue<bool>("RCDS:LaboratoryTrial") ||
            config.GetValue<bool>("RCDS:ForwardedHeaders:Enabled", true) ||
            config.GetValue<bool>("FORWARDEDHEADERS_ENABLED") ||
            config.GetValue<bool>("ASPNETCORE_FORWARDEDHEADERS_ENABLED") ||
            !config.GetValue<bool>("RCDS:DataProtection:EphemeralTrial") ||
            !config.GetValue<bool>("RCDS:RateLimiting:Enabled") ||
            !config.GetValue<bool>("RCDS:RateLimiting:UseGlobalLimiter") ||
            config["AllowedHosts"] != "rcds-laboratory.azurewebsites.net")
        {
            throw new InvalidOperationException("Public Laboratory configuration required.");
        }

        app.Use(async (context, next) =>
        {
            // A fixed partition for all visitors. Never infer identity from forwarding fields.
            context.Connection.RemoteIpAddress = System.Net.IPAddress.Loopback;
            if (context.Request.Path == "/")
            {
                context.Request.Path = "/Laboratory";
            }

            await next(context);
        });
    }

    // Exact matches only. The shared trial filter already admits Rcds007, CSS and health.
    internal static bool IsExplorerPath(string? path) => path is
        "/Laboratory" or
        "/Laboratory/Rcds001" or "/Laboratory/Rcds001/Feedback" or "/Laboratory/Rcds001/Chains" or
        "/Laboratory/Rcds002" or "/Laboratory/Rcds002/Gluing" or "/Laboratory/Rcds002/Sectors" or
        "/Laboratory/Rcds002/Digits" or "/Laboratory/Rcds002/Coalgebras" or "/Laboratory/Rcds002/Comparisons" or
        "/Laboratory/Rcds003" or "/Laboratory/Rcds003/Functor" or "/Laboratory/Rcds003/Morphisms" or
        "/Laboratory/Rcds003/FixedPoints" or "/Laboratory/Rcds003/Pairing" or
        "/Laboratory/Rcds004" or "/Laboratory/Rcds004/CausalSet" or "/Laboratory/Rcds004/Isomorphism" or
        "/Laboratory/Rcds005" or "/Laboratory/Rcds005/Unfold" or "/Laboratory/Rcds005/Norm" or
        "/Laboratory/Rcds005/Linearity" or "/Laboratory/Rcds005/Order" or "/Laboratory/Rcds005/Observation" or
        "/Laboratory/Rcds006" or "/Laboratory/Rcds006/Pair" or "/Laboratory/Rcds006/Family";
}
