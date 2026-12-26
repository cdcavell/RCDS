using System.Reflection;
using RCDS.Core.Rcds007;

namespace RCDS.Laboratory.Shared;

/// <summary>Reads the version of the engine that performed the calculations.</summary>
public static class LaboratoryCoreVersion
{
    /// <summary>Gets the informational version of the loaded RCDS.Core assembly.</summary>
    public static string Value { get; } =
        typeof(Rcds007RelationalClock).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
        ?? "unknown";
}
