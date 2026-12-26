namespace RCDS.Laboratory.Shared;

/// <summary>
/// Reads and validates one laboratory form submission, independently of the host that received it. A host supplies
/// the raw values of each field; this class keeps missing, empty, repeated and over-long fields distinct, bounds the
/// length before any parsing and collects the errors in the order in which the fields are read.
/// </summary>
/// <remarks>
/// Field names match without regard to case. Unknown input keys are ignored. Attempting to parse or retain
/// an undeclared field throws <see cref="ArgumentException"/> because the caller controls the field list.
/// A declared field missing from the input follows the normal required or optional validation path.
/// </remarks>
public class LaboratorySubmission
{
    private readonly Dictionary<string, List<string?>?> _submitted;
    private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<LaboratoryFieldError> _errors = [];

    /// <summary>Initializes a new instance of the <see cref="LaboratorySubmission"/> class.</summary>
    /// <param name="submitted">
    /// The raw values by field name. Every occurrence of a repeated field must be passed on, either in one list or in
    /// several entries; an empty list means no occurrence. A bare key supplies one empty string.
    /// </param>
    /// <param name="fields">The field names this form accepts.</param>
    public LaboratorySubmission(IEnumerable<KeyValuePair<string, IReadOnlyList<string?>>> submitted, IReadOnlyList<string> fields)
    {
        ArgumentNullException.ThrowIfNull(submitted);
        ArgumentNullException.ThrowIfNull(fields);

        // A null list marks a declared field that was not supplied.
        _submitted = new Dictionary<string, List<string?>?>(StringComparer.OrdinalIgnoreCase);
        foreach (string field in fields)
        {
            _submitted.Add(field, null);
        }

        foreach ((string name, IReadOnlyList<string?> values) in submitted)
        {
            if (!_submitted.TryGetValue(name, out List<string?>? known) || values.Count == 0)
            {
                continue;
            }

            Submitted = true;
            if (known is null)
            {
                _submitted[name] = [.. values];
            }
            else
            {
                known.AddRange(values);
            }
        }
    }

    /// <summary>Gets a value indicating whether any of the form's fields was supplied.</summary>
    public bool Submitted { get; }

    /// <summary>Gets the submitted values, by field name, for redisplay in the form.</summary>
    public IReadOnlyDictionary<string, string> Values => _values;

    /// <summary>Gets the validation errors collected so far, in the order in which the fields were read.</summary>
    public IReadOnlyList<LaboratoryFieldError> Errors => _errors;

    /// <summary>Gets a value indicating whether no validation error has been collected.</summary>
    public bool IsValid => _errors.Count == 0;

    /// <summary>Reads and parses an integer field within <paramref name="maxMagnitude"/> in absolute value.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="maxMagnitude">The largest accepted absolute value.</param>
    /// <param name="value">The parsed integer, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted integer.</returns>
    public bool TryInteger(string field, string label, int maxMagnitude, out long value)
    {
        value = 0;
        if (!TryRead(field, label, out string? text))
        {
            return false;
        }

        bool accepted = LaboratoryFieldParser.TryParseInteger(text!, maxMagnitude, out value, out string? reason);
        return Record(field, accepted, $"{label}: {reason}");
    }

    /// <summary>Reads a field that must hold one of <paramref name="choices"/> exactly.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="choices">The accepted values.</param>
    /// <param name="choice">The accepted value.</param>
    /// <returns><see langword="true"/> when the field holds an accepted value.</returns>
    public bool TryChoice(string field, string label, IReadOnlyList<string> choices, out string choice)
    {
        ArgumentNullException.ThrowIfNull(choices);

        choice = string.Empty;
        if (!TryRead(field, label, out string? text))
        {
            return false;
        }

        string trimmed = text!.Trim();
        bool accepted = choices.Contains(trimmed, StringComparer.Ordinal);
        choice = accepted ? trimmed : string.Empty;
        return Record(field, accepted, $"{label} must be one of: {string.Join(", ", choices)}.");
    }

    /// <summary>Reads a required field and parses it with a specimen parser.</summary>
    /// <typeparam name="T">The parsed type.</typeparam>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="parser">The parser, which returns an actionable error on rejection.</param>
    /// <param name="value">The parsed value, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted value.</returns>
    public bool TryParse<T>(string field, string label, LaboratoryParser<T> parser, out T? value)
    {
        ArgumentNullException.ThrowIfNull(parser);

        value = default;
        return TryRead(field, label, out string? text)
            && Record(field, parser(text!, label, out value, out string? error), error);
    }

    /// <summary>Reads a required field with an explicit character bound and parses it with a specimen parser.</summary>
    /// <typeparam name="T">The parsed type.</typeparam>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="maxCharacters">The largest accepted field length.</param>
    /// <param name="parser">The parser, which returns an actionable error on rejection.</param>
    /// <param name="value">The parsed value, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted value.</returns>
    public bool TryParse<T>(string field, string label, int maxCharacters, LaboratoryParser<T> parser, out T? value)
    {
        ArgumentNullException.ThrowIfNull(parser);

        value = default;
        return TryRead(field, label, maxCharacters, out string? text)
            && Record(field, parser(text!, label, out value, out string? error), error);
    }

    /// <summary>
    /// Reads an optional field and parses it with a specimen parser. An absent or blank field means that no value was
    /// supplied, and is accepted with <paramref name="supplied"/> set to <see langword="false"/>.
    /// </summary>
    /// <typeparam name="T">The parsed type.</typeparam>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="parser">The parser, which returns an actionable error on rejection.</param>
    /// <param name="value">The parsed value, when supplied and accepted.</param>
    /// <param name="supplied">Whether a nonblank value was supplied.</param>
    /// <returns><see langword="true"/> when the field is blank, absent or holds an accepted value.</returns>
    public bool TryParseOptional<T>(string field, string label, LaboratoryParser<T> parser, out T? value, out bool supplied)
    {
        ArgumentNullException.ThrowIfNull(parser);

        value = default;
        supplied = false;
        if (!TryReadOptional(field, label, out string? text))
        {
            return false;
        }

        if (text is null || text.Trim().Length == 0)
        {
            return true;
        }

        supplied = true;
        return Record(field, parser(text, label, out value, out string? error), error);
    }

    /// <summary>Records an error that involves more than one field, attached to <paramref name="field"/>.</summary>
    /// <param name="field">The field the error is attached to.</param>
    /// <param name="message">The actionable error message.</param>
    public void AddError(string field, string message) => _ = Record(field, false, message);

    /// <summary>
    /// Keeps a field's submitted value for redisplay without validating it, for a field whose bound depends on other
    /// fields that were not accepted. A repeated or over-long value is still rejected.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    public void Retain(string field, string label) => Retain(field, label, LaboratoryFieldLimits.MaxCharacters);

    /// <summary>
    /// Keeps a field's submitted value for redisplay without validating it, with an explicit character bound. A
    /// repeated or over-long value is still rejected.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="maxCharacters">The largest accepted number of characters.</param>
    public void Retain(string field, string label, int maxCharacters)
    {
        if (TryPeek(field, label, maxCharacters, out string? text) && text is not null)
        {
            Keep(field, text);
        }
    }

    /// <summary>Gets the submitted value of a field for redisplay, or the empty string.</summary>
    /// <param name="field">The field name.</param>
    /// <returns>The submitted value.</returns>
    public string ValueOf(string field) => _values.TryGetValue(field, out string? value) ? value : string.Empty;

    /// <summary>Reads a required field within the common character bound and keeps its value for redisplay.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="text">The raw value, when the field holds one acceptable value.</param>
    /// <returns><see langword="true"/> when the field holds one acceptable value.</returns>
    protected bool TryRead(string field, string label, out string? text) =>
        TryRead(field, label, LaboratoryFieldLimits.MaxCharacters, out text);

    /// <summary>Reads a required field with an explicit character bound and keeps its value for redisplay.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="maxCharacters">The largest accepted number of characters.</param>
    /// <param name="text">The raw value, when the field holds one acceptable value.</param>
    /// <returns><see langword="true"/> when the field holds one acceptable value.</returns>
    protected bool TryRead(string field, string label, int maxCharacters, out string? text)
    {
        if (!TryPeek(field, label, maxCharacters, out text))
        {
            return false;
        }

        if (text is null)
        {
            return Record(field, false, $"{label} is missing. Enter a value.");
        }

        Keep(field, text);
        return true;
    }

    /// <summary>Reads an optional field and keeps its value, if any, for redisplay.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="text">The raw value, or <see langword="null"/> when the field is absent.</param>
    /// <returns><see langword="true"/> when the field is absent or holds one acceptable value.</returns>
    protected bool TryReadOptional(string field, string label, out string? text)
    {
        if (!TryPeek(field, label, LaboratoryFieldLimits.MaxCharacters, out text))
        {
            return false;
        }

        if (text is not null)
        {
            Keep(field, text);
        }

        return true;
    }

    /// <summary>
    /// Reads a field without keeping its value. A repeated or over-long value is recorded as an error.
    /// </summary>
    /// <param name="field">The field name, which must be one of the declared fields.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="maxCharacters">The largest accepted number of characters.</param>
    /// <param name="text">The raw value, or <see langword="null"/> when the field is absent.</param>
    /// <returns><see langword="true"/> when the field is absent or holds one acceptable value.</returns>
    /// <exception cref="ArgumentException">The field was not declared for this form.</exception>
    protected bool TryPeek(string field, string label, int maxCharacters, out string? text)
    {
        IReadOnlyList<string?> values = _submitted.TryGetValue(field, out List<string?>? known)
            ? known ?? []
            : throw new ArgumentException($"The field \"{field}\" is not declared for this form.", nameof(field));

        return LaboratoryFieldParser.TryReadSingle(values, label, maxCharacters, out text, out string? error)
            || Record(field, false, error);
    }

    /// <summary>Keeps a submitted value for redisplay and for the reproducibility request.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="text">The raw value.</param>
    protected void Keep(string field, string text) => _values[field] = text;

    /// <summary>Records an error for a field unless it was accepted.</summary>
    /// <param name="field">The field the error is attached to.</param>
    /// <param name="accepted">Whether the field was accepted.</param>
    /// <param name="error">The actionable error message, when rejected.</param>
    /// <returns><paramref name="accepted"/>.</returns>
    protected bool Record(string field, bool accepted, string? error)
    {
        if (!accepted)
        {
            _errors.Add(new LaboratoryFieldError(field, error ?? $"{field} is not valid."));
        }

        return accepted;
    }
}
