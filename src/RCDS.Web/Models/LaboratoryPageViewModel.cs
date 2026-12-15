using RCDS.Web.Laboratory;

namespace RCDS.Web.Models;

/// <summary>View model for one RCDS laboratory demonstration page.</summary>
/// <typeparam name="TResult">The demonstration result type.</typeparam>
public sealed class LaboratoryPageViewModel<TResult>
    where TResult : class
{
    /// <summary>Gets the submitted form, its values for redisplay and its validation errors.</summary>
    public required LaboratoryForm Form { get; init; }

    /// <summary>Gets the calculation result, when the submission was valid.</summary>
    public TResult? Result { get; init; }

    /// <summary>Gets the plain-text reproducibility record of the calculation, when there is a result.</summary>
    public string? Reproducibility { get; init; }

    /// <summary>Gets the value to show in a field: the submitted value, or the default before any submission.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="defaultValue">The value shown before any submission.</param>
    /// <returns>The value to show.</returns>
    public string ValueOf(string field, string defaultValue) => Form.Submitted ? Form.ValueOf(field) : defaultValue;

    /// <summary>Gets the error for a field, or <see langword="null"/>.</summary>
    /// <param name="field">The field name.</param>
    /// <returns>The first error message for the field.</returns>
    public string? ErrorFor(string field) => Form.Errors.FirstOrDefault(error => error.Field == field)?.Message;
}
