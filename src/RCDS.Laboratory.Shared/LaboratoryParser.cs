namespace RCDS.Laboratory.Shared;

/// <summary>Parses one bounded field value, returning an actionable error message on rejection.</summary>
/// <typeparam name="T">The parsed type.</typeparam>
/// <param name="text">The raw field value, already bounded in length.</param>
/// <param name="label">The field label used in error messages.</param>
/// <param name="value">The parsed value, when accepted.</param>
/// <param name="error">The error message, when rejected.</param>
/// <returns><see langword="true"/> when the value is accepted.</returns>
public delegate bool LaboratoryParser<T>(string text, string label, out T? value, out string? error);
