using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage(
    "Naming",
    "CA1716:Identifiers should not match keywords",
    Justification = "Issue #384 names the project RCDS.Laboratory.Shared. 'Shared' is reserved in Visual Basic only, and this repository is C#.",
    Scope = "namespace",
    Target = "~N:RCDS.Laboratory.Shared.Tests")]
