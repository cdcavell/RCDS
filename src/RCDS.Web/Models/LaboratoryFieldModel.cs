namespace RCDS.Web.Models;

/// <summary>Describes one labelled laboratory input field for the shared field partial view.</summary>
/// <param name="Name">The field name, also used as the input id.</param>
/// <param name="Label">The visible label.</param>
/// <param name="Value">The value to show.</param>
/// <param name="Hint">The help text describing the accepted input.</param>
/// <param name="Error">The validation error, or <see langword="null"/>.</param>
/// <param name="InputMode">The virtual-keyboard hint for the input.</param>
public sealed record LaboratoryFieldModel(
    string Name,
    string Label,
    string Value,
    string Hint,
    string? Error,
    string InputMode = "text");
