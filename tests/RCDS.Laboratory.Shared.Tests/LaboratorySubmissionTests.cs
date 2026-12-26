namespace RCDS.Laboratory.Shared.Tests;

/// <summary>Host-independent form validation (issue #384), exercised without any web host.</summary>
public sealed class LaboratorySubmissionTests
{
    private static readonly string[] _fields = ["reading", "zero", "clock"];

    [Fact]
    public void NothingSupplied_IsNotASubmission()
    {
        LaboratorySubmission form = Form();

        Assert.False(form.Submitted);
        Assert.True(form.IsValid);
        Assert.Empty(form.Values);
    }

    [Fact]
    public void UndeclaredFields_AreIgnored()
    {
        LaboratorySubmission form = Form(("other", ["1"]));

        Assert.False(form.Submitted);
        Assert.Empty(form.Values);
    }

    [Fact]
    public void ReadingAnUndeclaredField_IsAProgrammingError() =>
        Assert.Throws<ArgumentException>(() => Form(("other", ["1"])).TryInteger("other", "Other", 16, out _));

    [Fact]
    public void MissingEmptyRepeatedAndOverlongValues_StayDistinctAndKeepReadingOrder()
    {
        var form = new LaboratorySubmission(
            Raw(("d", [new string('1', LaboratoryFieldLimits.MaxCharacters + 1)]), ("c", ["1", "1"]), ("b", [""])),
            ["a", "b", "c", "d"]);

        foreach (string field in new[] { "a", "b", "c", "d" })
        {
            Assert.False(form.TryInteger(field, field.ToUpperInvariant(), 16, out _));
        }

        Assert.Equal(
            [
                new LaboratoryFieldError("a", "A is missing. Enter a value."),
                new LaboratoryFieldError("b", "B: the entry is empty. Enter an integer."),
                new LaboratoryFieldError("c", "C was supplied more than once. Supply it once."),
                new LaboratoryFieldError("d", "D is longer than 100 characters. Shorten it."),
            ],
            form.Errors);
        Assert.Equal(["b"], form.Values.Keys);
    }

    [Fact]
    public void NamesMatchWithoutRegardToCase_AndCaseVariantsCountAsRepeats()
    {
        LaboratorySubmission single = Form(("READING", ["7"]));
        Assert.True(single.Submitted);
        Assert.True(single.TryInteger("reading", "Reading", 16, out long value));
        Assert.Equal(7, value);
        Assert.Equal("7", single.Values["reading"]);

        LaboratorySubmission repeated = Form(("reading", ["7"]), ("Reading", ["7"]));
        Assert.False(repeated.TryInteger("reading", "Reading", 16, out _));
        Assert.Equal("Reading was supplied more than once. Supply it once.", Assert.Single(repeated.Errors).Message);
    }

    [Fact]
    public void RedisplayAndRetention_UseTheSameCaseInsensitiveFieldIdentity()
    {
        LaboratorySubmission form = Form(("Reading", ["7"]));

        Assert.True(form.TryInteger("reading", "Reading", 16, out _));
        Assert.Equal("7", form.ValueOf("READING"));
        form.Retain("READING", "Reading");
        Assert.Equal("reading", Assert.Single(form.Values).Key);
    }

    [Fact]
    public void EmptyListAlone_DoesNotSubmitTheForm()
    {
        LaboratorySubmission form = Form(("reading", []));

        Assert.False(form.Submitted);
        Assert.False(form.TryInteger("reading", "Reading", 16, out _));
        Assert.Equal("Reading is missing. Enter a value.", Assert.Single(form.Errors).Message);
    }

    [Fact]
    public void NullValue_CountsAsEmptyAndAnEmptyListAsMissing()
    {
        LaboratorySubmission form = Form(("reading", [null]), ("zero", []));

        Assert.True(form.Submitted);
        Assert.False(form.TryInteger("reading", "Reading", 16, out _));
        Assert.False(form.TryInteger("zero", "Zero", 16, out _));
        Assert.Equal(["Reading: the entry is empty. Enter an integer.", "Zero is missing. Enter a value."], form.Errors.Select(error => error.Message));
    }

    [Theory]
    [InlineData("-16", -16)]
    [InlineData(" +16 ", 16)]
    public void AcceptedInteger_KeepsTheRawValue(string text, long expected)
    {
        LaboratorySubmission form = Form(("reading", [text]));

        Assert.True(form.TryInteger("reading", "Reading", 16, out long value));
        Assert.Equal(expected, value);
        Assert.Equal(text, form.ValueOf("reading"));
        Assert.True(form.IsValid);
    }

    [Theory]
    [InlineData("-17", "Reading: -17 is outside the supported range -16 to 16.")]
    [InlineData("1.5", "Reading: \"1.5\" is not an integer.")]
    public void RejectedInteger_KeepsTheRawValueForRedisplay(string text, string message)
    {
        LaboratorySubmission form = Form(("reading", [text]));

        Assert.False(form.TryInteger("reading", "Reading", 16, out _));
        Assert.StartsWith(message, Assert.Single(form.Errors).Message, StringComparison.Ordinal);
        Assert.Equal(text, form.ValueOf("reading"));
    }

    [Theory]
    [InlineData("2", true)]
    [InlineData(" 2 ", true)]
    [InlineData("3", false)]
    [InlineData("", false)]
    [InlineData("1,2", false)]
    public void Choice_AcceptsOnlyTheListedValues(string text, bool accepted)
    {
        LaboratorySubmission form = Form(("clock", [text]));

        Assert.Equal(accepted, form.TryChoice("clock", "Clock", ["1", "2"], out string choice));
        Assert.Equal(accepted ? "2" : string.Empty, choice);
        Assert.Equal(accepted ? [] : ["Clock must be one of: 1, 2."], form.Errors.Select(error => error.Message));
    }

    [Fact]
    public void Parser_RunsOnlyAfterTheLengthBound()
    {
        LaboratorySubmission form = Form(("reading", ["12345"]), ("zero", ["1234"]));
        int calls = 0;
        bool Count(string text, string label, out int value, out string? error)
        {
            calls++;
            value = text.Length;
            error = null;
            return true;
        }

        Assert.False(form.TryParse<int>("reading", "Reading", 4, Count, out _));
        Assert.Equal(0, calls);
        Assert.True(form.TryParse<int>("zero", "Zero", 4, Count, out int length));
        Assert.Equal(4, length);
        Assert.Equal("Reading is longer than 4 characters. Shorten it.", Assert.Single(form.Errors).Message);
    }

    [Fact]
    public void OptionalField_BlankOrAbsentIsAcceptedAsNotSupplied()
    {
        LaboratorySubmission form = Form(("reading", ["  "]));
        static bool Reject(string text, string label, out int value, out string? error)
        {
            value = 0;
            error = $"{label} rejected.";
            return false;
        }

        Assert.True(form.TryParseOptional<int>("reading", "Reading", Reject, out _, out bool supplied));
        Assert.False(supplied);
        Assert.True(form.TryParseOptional<int>("zero", "Zero", Reject, out _, out supplied));
        Assert.False(supplied);
        Assert.Equal(["reading"], form.Values.Keys);
    }

    [Fact]
    public void Retain_KeepsAValueWithoutParsingButStillRejectsRepeats()
    {
        LaboratorySubmission form = Form(("reading", ["abc"]), ("zero", ["1", "2"]));

        form.Retain("reading", "Reading");
        form.Retain("zero", "Zero");
        form.Retain("clock", "Clock");

        Assert.Equal("abc", form.ValueOf("reading"));
        Assert.Equal(string.Empty, form.ValueOf("zero"));
        Assert.Equal("zero", Assert.Single(form.Errors).Field);
    }

    private static LaboratorySubmission Form(params (string Name, string?[] Values)[] submitted) => new(Raw(submitted), _fields);

    private static IEnumerable<KeyValuePair<string, IReadOnlyList<string?>>> Raw(params (string Name, string?[] Values)[] submitted) =>
        submitted.Select(field => KeyValuePair.Create<string, IReadOnlyList<string?>>(field.Name, field.Values));
}
