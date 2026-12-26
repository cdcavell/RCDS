using RCDS.Core.Rcds003;
using RCDS.Laboratory.Shared;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Adapts the query string of one MVC request to the shared <see cref="LaboratorySubmission"/> and adds the field
/// types of the explorers that exist only in this application. The form is stateless: every value comes from the
/// current request, and nothing is stored.
/// </summary>
/// <param name="query">The request query string.</param>
/// <param name="fields">The field names this form accepts.</param>
public sealed class LaboratoryForm(IQueryCollection query, IReadOnlyList<string> fields)
    : LaboratorySubmission(ValuesOf(query), fields)
{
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
        if (!TryPeek(field, label, LaboratoryFieldLimits.MaxCharacters, out string? text))
        {
            return false;
        }

        // A blank optional state is not kept, so it does not enter the reproducibility request.
        if (text is null || text.Trim().Length == 0)
        {
            return true;
        }

        Keep(field, text);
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

    // StringValues is itself a list of the submitted values, so repeated keys stay separate and are never joined.
    private static IEnumerable<KeyValuePair<string, IReadOnlyList<string?>>> ValuesOf(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        return query.Select(pair => KeyValuePair.Create<string, IReadOnlyList<string?>>(pair.Key, pair.Value));
    }
}
