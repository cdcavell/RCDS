using RCDS.Core.Rcds003;

namespace RCDS.Web.Laboratory;

/// <summary>A validation error tied to one laboratory input field.</summary>
/// <param name="Field">The field name, which is also the id of its input element.</param>
/// <param name="Message">The actionable error message.</param>
public sealed record LaboratoryFieldError(string Field, string Message);

/// <summary>Parses one bounded field value, returning an actionable error message on rejection.</summary>
/// <typeparam name="T">The parsed type.</typeparam>
/// <param name="text">The raw field value, already bounded in length.</param>
/// <param name="label">The field label used in error messages.</param>
/// <param name="value">The parsed value, when accepted.</param>
/// <param name="error">The error message, when rejected.</param>
/// <returns><see langword="true"/> when the value is accepted.</returns>
public delegate bool LaboratoryParser<T>(string text, string label, out T? value, out string? error);

/// <summary>
/// Reads one laboratory form submission from the query string. The form is stateless: every value comes from the
/// current request, and nothing is stored.
/// </summary>
public sealed class LaboratoryForm
{
    private readonly IQueryCollection _query;
    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);
    private readonly List<LaboratoryFieldError> _errors = [];

    /// <summary>Initializes a new instance of the <see cref="LaboratoryForm"/> class.</summary>
    /// <param name="query">The request query string.</param>
    /// <param name="fields">The field names this form accepts.</param>
    public LaboratoryForm(IQueryCollection query, IReadOnlyList<string> fields)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(fields);

        _query = query;
        Submitted = fields.Any(query.ContainsKey);
    }

    /// <summary>Gets a value indicating whether any of the form's fields was supplied.</summary>
    public bool Submitted { get; }

    /// <summary>Gets the submitted values, by field name, for redisplay in the form.</summary>
    public IReadOnlyDictionary<string, string> Values => _values;

    /// <summary>Gets the validation errors collected so far.</summary>
    public IReadOnlyList<LaboratoryFieldError> Errors => _errors;

    /// <summary>Gets a value indicating whether no validation error has been collected.</summary>
    public bool IsValid => _errors.Count == 0;

    /// <summary>Reads and parses a vector field.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="vector">The parsed vector, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted vector.</returns>
    public bool TryVector(string field, string label, out long[] vector)
    {
        vector = [];
        return TryRead(field, label, out string? text)
            && Record(field, LaboratoryInputParser.TryParseVector(text!, label, out vector, out string? error), error);
    }

    /// <summary>Reads and parses a scalar field.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="scalar">The parsed scalar, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted scalar.</returns>
    public bool TryScalar(string field, string label, out long scalar)
    {
        scalar = 0;
        return TryRead(field, label, out string? text)
            && Record(field, LaboratoryInputParser.TryParseScalar(text!, label, out scalar, out string? error), error);
    }

    /// <summary>Reads and parses a prefix-length field.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="length">The common length of the compared vectors.</param>
    /// <param name="prefixLength">The parsed prefix length, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted prefix length.</returns>
    public bool TryPrefixLength(string field, string label, int length, out int prefixLength)
    {
        prefixLength = 0;
        return TryRead(field, label, out string? text)
            && Record(
                field,
                LaboratoryInputParser.TryParsePrefixLength(text!, label, length, out prefixLength, out string? error),
                error);
    }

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

        bool accepted = LaboratoryInputParser.TryParseInteger(text!, maxMagnitude, out value, out string? reason);
        return Record(field, accepted, $"{label}: {reason}");
    }

    /// <summary>Reads and parses an RCDS-006 domain dimension field.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="dimension">The parsed dimension, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted dimension.</returns>
    public bool TryDimension(string field, string label, out int dimension)
    {
        dimension = 0;
        return TryRead(field, label, out string? text)
            && Record(field, Rcds006InputParser.TryParseDimension(text!, label, out dimension, out string? error), error);
    }

    /// <summary>Reads and parses an RCDS-006 state vector field with exactly <paramref name="dimension"/> coordinates.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="dimension">The domain dimension.</param>
    /// <param name="vector">The parsed vector, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted vector.</returns>
    public bool TryState(string field, string label, int dimension, out long[] vector)
    {
        vector = [];
        return TryRead(field, label, out string? text)
            && Record(field, Rcds006InputParser.TryParseState(text!, label, dimension, out vector, out string? error), error);
    }

    /// <summary>
    /// Reads an optional RCDS-006 state vector field. An absent or blank field means that no vector was supplied;
    /// otherwise the vector must have exactly <paramref name="dimension"/> coordinates.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="dimension">The domain dimension.</param>
    /// <param name="vector">The parsed vector, or <see langword="null"/> when none was supplied.</param>
    /// <returns><see langword="true"/> when the field is blank, absent or holds an accepted vector.</returns>
    public bool TryOptionalState(string field, string label, int dimension, out long[]? vector)
    {
        vector = null;
        if (!LaboratoryInputParser.TryReadSingle(_query[field], label, out string? text, out string? readError))
        {
            return Record(field, false, readError);
        }

        if (text is null || text.Trim().Length == 0)
        {
            return true;
        }

        _values[field] = text;
        bool accepted = Rcds006InputParser.TryParseState(text, label, dimension, out long[] parsed, out string? error);
        vector = accepted ? parsed : null;
        return Record(field, accepted, error);
    }

    /// <summary>Reads and parses an RCDS-006 family field, bounded by <see cref="Rcds006Limits.MaxFamilyCharacters"/>.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="dimension">The domain dimension.</param>
    /// <param name="observations">The parsed matrices in original order.</param>
    /// <returns><see langword="true"/> when the field holds an accepted family.</returns>
    public bool TryFamily(string field, string label, int dimension, out IReadOnlyList<IReadOnlyList<int[]>> observations)
    {
        observations = [];
        return TryRead(field, label, Rcds006Limits.MaxFamilyCharacters, out string? text)
            && Record(
                field,
                Rcds006InputParser.TryParseFamily(text!, label, dimension, out observations, out string? error),
                error);
    }

    /// <summary>Reads and parses an RCDS-003 carrier size field.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="size">The parsed size, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted size.</returns>
    public bool TryCarrierSize(string field, string label, out int size)
    {
        size = 0;
        return TryRead(field, label, out string? text)
            && Record(field, Rcds003InputParser.TryParseSize(text!, label, out size, out string? error), error);
    }

    /// <summary>Reads and parses a natural-number field from 0 to <paramref name="max"/>.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="max">The largest accepted value.</param>
    /// <param name="value">The parsed number, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted number.</returns>
    public bool TryNatural(string field, string label, long max, out long value)
    {
        value = 0;
        return TryRead(field, label, out string? text)
            && Record(field, Rcds003InputParser.TryParseBoundedNatural(text!, label, max, out value, out string? error), error);
    }

    /// <summary>
    /// Reads and parses an RCDS-003 function value table. An absent field is an error; a blank field is the empty
    /// function, accepted only when <paramref name="sourceSize"/> is 0.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="sourceSize">The size of the source set.</param>
    /// <param name="targetSize">The size of the target set.</param>
    /// <param name="function">The parsed function, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted function.</returns>
    public bool TryFunction(string field, string label, int sourceSize, int targetSize, out FiniteFunction? function)
    {
        function = null;
        return TryRead(field, label, out string? text)
            && Record(
                field,
                Rcds003InputParser.TryParseFunction(text!, label, sourceSize, targetSize, out function, out string? error),
                error);
    }

    /// <summary>
    /// Reads an optional RCDS-003 function value table: an absent or blank field means that none was supplied, except
    /// that a blank field is the empty function when <paramref name="sourceSize"/> is 0.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="sourceSize">The size of the source set.</param>
    /// <param name="targetSize">The size of the target set.</param>
    /// <param name="function">The parsed function, or <see langword="null"/> when none was supplied.</param>
    /// <returns><see langword="true"/> when the field is blank, absent or holds an accepted function.</returns>
    public bool TryOptionalFunction(string field, string label, int sourceSize, int targetSize, out FiniteFunction? function)
    {
        function = null;
        return TryReadOptional(field, label, out string? text)
            && (text is null
            || (text.Trim().Length == 0 && sourceSize > 0)
            || Record(
                field,
                Rcds003InputParser.TryParseFunction(text, label, sourceSize, targetSize, out function, out string? error),
                error));
    }

    /// <summary>
    /// Reads and parses exactly <paramref name="count"/> ordered pairs of elements of a set of size
    /// <paramref name="size"/>, as a function into <c>P(X)</c>. A blank field is the empty list.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="count">The required number of pairs.</param>
    /// <param name="size">The size of the set the pair components belong to.</param>
    /// <param name="function">The parsed function, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds accepted pairs.</returns>
    public bool TryPairFunction(string field, string label, int count, int size, out FiniteFunction? function)
    {
        function = null;
        return TryRead(field, label, out string? text)
            && Record(
                field,
                Rcds003InputParser.TryParsePairFunction(text!, label, count, size, out function, out string? error),
                error);
    }

    /// <summary>
    /// Reads an optional list of ordered pairs: an absent or blank field means that none was supplied, except that a
    /// blank field is the empty function when <paramref name="count"/> is 0.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="count">The required number of pairs.</param>
    /// <param name="size">The size of the set the pair components belong to.</param>
    /// <param name="function">The parsed function, or <see langword="null"/> when none was supplied.</param>
    /// <returns><see langword="true"/> when the field is blank, absent or holds accepted pairs.</returns>
    public bool TryOptionalPairFunction(string field, string label, int count, int size, out FiniteFunction? function)
    {
        function = null;
        return TryReadOptional(field, label, out string? text)
            && (text is null
            || (text.Trim().Length == 0 && count > 0)
            || Record(
                field,
                Rcds003InputParser.TryParsePairFunction(text, label, count, size, out function, out string? error),
                error));
    }

    /// <summary>Reads and parses an RCDS-001 integer prefix field.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="prefix">The parsed prefix, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted prefix.</returns>
    public bool TryPrefix(string field, string label, out long[] prefix)
    {
        prefix = [];
        return TryRead(field, label, out string? text)
            && Record(field, Rcds001InputParser.TryParsePrefix(text!, label, out prefix, out string? error), error);
    }

    /// <summary>
    /// Reads an optional RCDS-001 integer prefix field that must have exactly <paramref name="length"/> letters. An
    /// absent or blank field means that none was supplied, except that a blank field is the empty prefix when
    /// <paramref name="length"/> is 0.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="length">The required length.</param>
    /// <param name="prefix">The parsed prefix, or <see langword="null"/> when none was supplied.</param>
    /// <returns><see langword="true"/> when the field is blank, absent or holds an accepted prefix.</returns>
    public bool TryOptionalPrefix(string field, string label, int length, out long[]? prefix)
    {
        prefix = null;
        if (!TryReadOptional(field, label, out string? text))
        {
            return false;
        }

        if (text is null || (text.Trim().Length == 0 && length > 0))
        {
            return true;
        }

        if (!Record(field, Rcds001InputParser.TryParsePrefix(text, label, out long[] parsed, out string? error), error))
        {
            return false;
        }

        prefix = parsed;
        return Record(
            field,
            parsed.Length == length,
            $"{label} has length {parsed.Length} but the input x has length {length}. Enter one letter for each input letter, or leave the field blank.");
    }

    /// <summary>Reads and parses an RCDS-001 alphabet size field.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="alphabetSize">The parsed size, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted size.</returns>
    public bool TryAlphabetSize(string field, string label, out int alphabetSize)
    {
        alphabetSize = 0;
        return TryRead(field, label, out string? text)
            && Record(field, Rcds001InputParser.TryParseAlphabetSize(text!, label, out alphabetSize, out string? error), error);
    }

    /// <summary>Reads and parses an RCDS-001 census depth field, bounded by the alphabet size.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="alphabetSize">The accepted alphabet size.</param>
    /// <param name="depth">The parsed depth, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted depth.</returns>
    public bool TryDepth(string field, string label, int alphabetSize, out int depth)
    {
        depth = 0;
        return TryRead(field, label, out string? text)
            && Record(field, Rcds001InputParser.TryParseDepth(text!, label, alphabetSize, out depth, out string? error), error);
    }

    /// <summary>Reads and parses a letter of the alphabet <c>{0, …, a − 1}</c>.</summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="alphabetSize">The accepted alphabet size.</param>
    /// <param name="letter">The parsed letter, when accepted.</param>
    /// <returns><see langword="true"/> when the field holds an accepted letter.</returns>
    public bool TryLetter(string field, string label, int alphabetSize, out int letter)
    {
        letter = 0;
        return TryRead(field, label, out string? text)
            && Record(field, Rcds001InputParser.TryParseLetter(text!, label, alphabetSize, out letter, out string? error), error);
    }

    /// <summary>
    /// Reads an optional RCDS-001 function <c>R^N → R^N</c> on words. An absent or blank field means that none was supplied.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="alphabetSize">The accepted alphabet size.</param>
    /// <param name="depth">The accepted depth.</param>
    /// <param name="function">The parsed value codes, or <see langword="null"/> when none was supplied.</param>
    /// <returns><see langword="true"/> when the field is blank, absent or holds an accepted function.</returns>
    public bool TryOptionalWordFunction(string field, string label, int alphabetSize, int depth, out int[]? function)
    {
        function = null;
        if (!TryReadOptional(field, label, out string? text))
        {
            return false;
        }

        if (text is null || text.Trim().Length == 0)
        {
            return true;
        }

        bool accepted = Rcds001InputParser.TryParseWordFunction(text, label, alphabetSize, depth, out int[] parsed, out string? error);
        function = accepted ? parsed : null;
        return Record(field, accepted, error);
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

    /// <summary>Reads a required field and parses it with a specimen parser (used by the RCDS-002 explorer).</summary>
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

    /// <summary>Reads a required field with an explicit character bound and parses it with a specimen parser (used by the RCDS-004 explorer).</summary>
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

    /// <summary>Records an error when two accepted vectors have different lengths.</summary>
    /// <param name="field">The field the error is attached to.</param>
    /// <param name="first">The first vector.</param>
    /// <param name="second">The second vector.</param>
    /// <param name="firstLabel">The first vector's label.</param>
    /// <param name="secondLabel">The second vector's label.</param>
    /// <returns><see langword="true"/> when the lengths match.</returns>
    public bool RequireSameLength(string field, long[] first, long[] second, string firstLabel, string secondLabel)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        return Record(
            field,
            first.Length == second.Length,
            $"{firstLabel} has length {first.Length} but {secondLabel} has length {second.Length}. "
                + "Enter two vectors of the same length.");
    }

    /// <summary>
    /// Keeps a field's submitted value for redisplay without validating it, for a field whose bound depends on other
    /// fields that were not accepted. A repeated or over-long value is still rejected.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    public void Retain(string field, string label) => Retain(field, label, LaboratoryLimits.MaxFieldCharacters);

    /// <summary>
    /// Keeps a field's submitted value for redisplay without validating it, with an explicit character bound. A
    /// repeated or over-long value is still rejected.
    /// </summary>
    /// <param name="field">The field name.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="maxCharacters">The largest accepted number of characters.</param>
    public void Retain(string field, string label, int maxCharacters)
    {
        if (!LaboratoryInputParser.TryReadSingle(_query[field], label, maxCharacters, out string? text, out string? error))
        {
            _ = Record(field, false, error);
        }
        else if (text is not null)
        {
            _values[field] = text;
        }
    }

    /// <summary>Gets the submitted value of a field for redisplay, or the empty string.</summary>
    /// <param name="field">The field name.</param>
    /// <returns>The submitted value.</returns>
    public string ValueOf(string field) => _values.TryGetValue(field, out string? value) ? value : string.Empty;

    private bool TryRead(string field, string label, out string? text) =>
        TryRead(field, label, LaboratoryLimits.MaxFieldCharacters, out text);

    private bool TryRead(string field, string label, int maxCharacters, out string? text)
    {
        if (!LaboratoryInputParser.TryReadSingle(_query[field], label, maxCharacters, out text, out string? error))
        {
            return Record(field, false, error);
        }

        if (text is null)
        {
            return Record(field, false, $"{label} is missing. Enter a value.");
        }

        _values[field] = text;
        return true;
    }

    private bool TryReadOptional(string field, string label, out string? text)
    {
        if (!LaboratoryInputParser.TryReadSingle(_query[field], label, out text, out string? readError))
        {
            return Record(field, false, readError);
        }

        if (text is not null)
        {
            _values[field] = text;
        }

        return true;
    }

    private bool Record(string field, bool accepted, string? error)
    {
        if (!accepted)
        {
            _errors.Add(new LaboratoryFieldError(field, error ?? $"{field} is not valid."));
        }

        return accepted;
    }
}
