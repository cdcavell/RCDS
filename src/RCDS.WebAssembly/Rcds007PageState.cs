using RCDS.Laboratory.Shared;

namespace RCDS.WebAssembly;

/// <summary>
/// Everything the page shows for one address. A new address gets a new state, so no earlier result, record or error can
/// remain. Validation and calculation are those of <see cref="Rcds007Operation"/>.
/// </summary>
public sealed class Rcds007PageState
{
    private readonly LaboratorySubmission _submission;

    /// <summary>Initializes a new instance of the <see cref="Rcds007PageState"/> class.</summary>
    /// <param name="address">The address of the page.</param>
    public Rcds007PageState(string address)
    {
        Address = Rcds007Address.WithoutFragment(address);
        _submission = new LaboratorySubmission(Rcds007Address.Values(address), Rcds007Fields.Names);
        Outcome = Rcds007Operation.Run(_submission, () => Rcds007Address.MvcPath + Rcds007Address.Query(_submission.Values));
    }

    /// <summary>Gets the address without its fragment.</summary>
    public string Address { get; }

    /// <summary>Gets the outcome of the submission.</summary>
    public Rcds007Outcome Outcome { get; }

    /// <summary>Gets the validation errors in field order.</summary>
    public IReadOnlyList<LaboratoryFieldError> Errors => _submission.Errors;

    /// <summary>Gets the first error of a field, or <see langword="null"/>.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The error message.</returns>
    public string? ErrorFor(Rcds007Field field)
    {
        ArgumentNullException.ThrowIfNull(field);

        return Errors.FirstOrDefault(error => error.Field == field.Name)?.Message;
    }

    /// <summary>Gets the text to show in a field: the submitted value, or the default before any submission.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The text to show.</returns>
    public string ValueOf(Rcds007Field field)
    {
        ArgumentNullException.ThrowIfNull(field);

        string value = _submission.Submitted ? _submission.ValueOf(field.Name) : field.DefaultValue;
        // Validate the original query first. Only the editable text must match a single-line MVC input.
        return field == Rcds007Fields.Clock
            ? value
            : value.Replace("\r", string.Empty, StringComparison.Ordinal)
                .Replace("\n", string.Empty, StringComparison.Ordinal)
                .Replace('\0', '\uFFFD');
    }

    /// <summary>
    /// Gets the clock particle to select. An unaccepted value has no option, so the first one is selected, as a browser does
    /// on the MVC page.
    /// </summary>
    /// <returns>One of the values of <see cref="Rcds007Fields.ClockChoices"/>.</returns>
    public string SelectedClock()
    {
        string submitted = ValueOf(Rcds007Fields.Clock).Trim();
        return (Rcds007Fields.ClockChoices.FirstOrDefault(choice => choice.Value == submitted) ?? Rcds007Fields.ClockChoices[0]).Value;
    }
}
