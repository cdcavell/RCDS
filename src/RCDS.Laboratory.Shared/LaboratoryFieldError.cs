namespace RCDS.Laboratory.Shared;

/// <summary>A validation error tied to one laboratory input field.</summary>
/// <param name="Field">The field name, which is also the id of its input element.</param>
/// <param name="Message">The actionable error message.</param>
public sealed record LaboratoryFieldError(string Field, string Message);
