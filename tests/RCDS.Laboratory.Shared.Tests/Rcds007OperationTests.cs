using System.Globalization;
using System.Reflection;
using RCDS.Core.Rcds007;

namespace RCDS.Laboratory.Shared.Tests;

/// <summary>
/// The shared RCDS-007 operation (issue #385), exercised without any web host. The expected descriptions and records
/// were taken from the MVC application before the extraction (main at 82fbfce).
/// </summary>
public sealed class Rcds007OperationTests
{
    private const string _request = "/host?encoded=%2B1";

    [Fact]
    public void NothingSupplied_IsUntouched()
    {
        LaboratorySubmission form = Form(("other", ["1"]));
        Rcds007Outcome outcome = Run(form);

        Assert.Equal(Rcds007State.Untouched, outcome.State);
        Assert.Null(outcome.Evaluation);
        Assert.Empty(form.Errors);
    }

    [Theory]
    [InlineData("reading", "17", "Clock reading index: 17 is outside the supported range -16 to 16.")]
    [InlineData("reading", "-17", "Clock reading index: -17 is outside the supported range -16 to 16.")]
    [InlineData("zero", "17", "Zero-state shift index: 17 is outside the supported range -16 to 16.")]
    [InlineData("zero", "-17", "Zero-state shift index: -17 is outside the supported range -16 to 16.")]
    [InlineData("compare", "17", "Comparison reading index: 17 is outside the supported range -16 to 16.")]
    [InlineData("compare", "-17", "Comparison reading index: -17 is outside the supported range -16 to 16.")]
    [InlineData("zero", "", "Zero-state shift index: the entry is empty. Enter an integer.")]
    [InlineData("compare", "1.5", "Comparison reading index: \"1.5\" is not an integer. Use digits with an optional leading sign; decimals, exponents and other symbols are not accepted.")]
    [InlineData("clock", "0", "Clock particle must be one of: 1, 2.")]
    [InlineData("clock", "3", "Clock particle must be one of: 1, 2.")]
    [InlineData("clock", "+1", "Clock particle must be one of: 1, 2.")]
    public void OneInvalidField_IsRejectedWithoutResultRecordOrRequest(string field, string value, string message)
    {
        LaboratorySubmission form = Form([.. Valid().Select(pair => pair.Name == field ? (field, [value]) : pair)]);
        Rcds007Outcome outcome = Rcds007Operation.Run(form, () => throw new InvalidOperationException("No request belongs to a rejected submission."));

        Assert.Equal(Rcds007State.Rejected, outcome.State);
        Assert.Null(outcome.Evaluation);
        Assert.Equal([new LaboratoryFieldError(field, message)], form.Errors);
        Assert.Equal(value, form.ValueOf(field));
    }

    [Fact]
    public void SeveralInvalidFields_AreAllReportedInFieldOrder()
    {
        LaboratorySubmission form = Form(("clock", ["3"]), ("compare", ["5", "5"]), ("reading", ["-17"]));

        Assert.Equal(Rcds007State.Rejected, Run(form).State);
        Assert.Equal(Rcds007Fields.Names, form.Errors.Select(error => error.Field));
    }

    [Fact]
    public void EveryAcceptedSubmission_ReportsTheEngineResult()
    {
        int limit = Rcds007Limits.MaxQuarterTurnIndex;
        for (int reading = -limit; reading <= limit; reading++)
        {
            for (int zero = -limit; zero <= limit; zero++)
            {
                for (int compare = -limit; compare <= limit; compare++)
                {
                    for (int clock = 1; clock <= 2; clock++)
                    {
                        Rcds007Evaluation evaluation = Evaluate(Number(reading), Number(zero), Number(compare), Number(clock));

                        Assert.Equal(Rcds007RelationalClock.Evaluate(reading, zero, compare, clock), evaluation.Result);
                        Assert.Equal(7, evaluation.Descriptions.Count);
                        Assert.Equal(Rcds007Reproducibility.For(_request, evaluation.Result), evaluation.Record);
                    }
                }
            }
        }
    }

    // Recurrence, orthogonality, zero shift, swapped clock, distinct projectors, equal vectors and both endpoints.
    [Theory]
    [InlineData("1", "0", "5", "1", "E(J_2x | tau) = 1/2 (O2/O5)", "1", "same projector", "opposite vector (same projector)", "-i", "J_2x(tau) = -Jy")]
    [InlineData("1", "0", "3", "1", "E(J_2x | tau) = 1/2 (O2/O5)", "0", "orthogonal", "neither equal nor opposite", "-i", "J_2x(tau) = -Jy")]
    [InlineData("1", "1", "5", "1", "E(J_2x | tau) = 0 (O2/O5)", "1", "same projector", "opposite vector (same projector)", "-1", "J_2x(tau) = -Jy")]
    [InlineData("1", "0", "5", "2", "E(J_1x | tau) = -1/2 (O2/O5)", "1", "same projector", "opposite vector (same projector)", "-i", "J_1x(tau) = -Jy")]
    [InlineData("2", "0", "3", "1", "E(J_2x | tau) = 0 (O2/O5)", "1/2", "distinct and nonorthogonal", "neither equal nor opposite", "-1", "J_2x(tau) = -Jx")]
    [InlineData("-1", "0", "7", "1", "E(J_2x | tau) = -1/2 (O2/O5)", "1", "same projector", "same vector", "i", "J_2x(tau) = Jy")]
    [InlineData("-16", "16", "16", "1", "E(J_2x | tau) = 0 (O2/O5)", "1", "same projector", "same vector", "1", "J_2x(tau) = Jx")]
    [InlineData("16", "-16", "-16", "2", "E(J_1x | tau) = 0 (O2/O5)", "1", "same projector", "same vector", "1", "J_1x(tau) = Jx")]
    public void Descriptions_MatchTheBaseline(
        string reading,
        string zero,
        string compare,
        string clock,
        string expectation,
        string overlap,
        string projectors,
        string spinors,
        string offDiagonal,
        string restObservable)
    {
        Assert.Equal(
            [
                "Conditioning probability D(tau): 1/2 (O1; nonzero)",
                "Conditional expectation: " + expectation,
                $"Clock-projector overlap: |<tau|tau-prime>|^2 = {overlap} (O4)",
                "Projector relation: " + projectors,
                "Spinor relation: " + spinors,
                $"Clock projector: P = 1/2 [[1, {offDiagonal}], [conjugate, 1]]",
                "Rest observable: " + restObservable,
            ],
            Evaluate(reading, zero, compare, clock).Descriptions.Select(Text));
    }

    [Fact]
    public void Record_MatchesTheBaseline()
    {
        string version = typeof(Rcds007RelationalClock).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;

        Assert.Equal(
            string.Join('\n',
                "RCDS interactive laboratory, RCDS-007 two-spin relational-clock specimen. Independent human review pending (issue #204). Bounded exact illustration, not proof, physical validation or a derivation of temporal order.",
                "Declared model: n = 2, j = 1/2, hbar = 1, H_c = H_r = omega J_z, stationary state (|up,down> + i|down,up>)/sqrt(2), zero state |+x>, A = J_x on the rest particle.",
                "Inputs: omega tau = 1 pi/2; omega delta = 0 pi/2; comparison omega tau' = 5 pi/2; clock particle 2; rest particle 1.",
                "Conditioning probability: 1/2; conditional expectation: -1/2; clock overlap squared: 1.",
                "Same projector: yes; orthogonal projectors: no; same clock vector: no; opposite clock vector: yes.",
                "Request: /host?encoded=%2B1",
                "RCDS.Core version: " + version),
            Evaluate("+1", "0", " 5 ", "2").Record.ReplaceLineEndings("\n"));
    }

    [Fact]
    public void SignsAndDigits_DoNotDependOnTheCurrentCulture()
    {
        Rcds007Evaluation expected = Evaluate("-15", "0", "-16", "1");
        CultureInfo original = CultureInfo.CurrentCulture;
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NegativeSign = "\u2212";
        try
        {
            CultureInfo.CurrentCulture = culture;
            Rcds007Evaluation actual = Evaluate("-15", "0", "-16", "1");

            Assert.Equal(expected.Record, actual.Record);
            Assert.Equal(expected.Descriptions.Select(Text), actual.Descriptions.Select(Text));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void DefaultsAndPresets_AreAcceptedAndKeepTheirOrder()
    {
        string[] defaults = [Rcds007Fields.Reading.DefaultValue, Rcds007Fields.Zero.DefaultValue, Rcds007Fields.Compare.DefaultValue, Rcds007Fields.Clock.DefaultValue];

        Assert.Equal(["1", "0", "5", "1"], defaults);
        Assert.Equal(
            ["1 0 5 1", "1 0 3 1", "1 1 5 1", "1 0 5 2"],
            Rcds007Presets.All.Select(preset => string.Join(' ', preset.Values.Select(pair => pair.Value))));
        Assert.All(Rcds007Presets.All, preset =>
        {
            Assert.Equal(Rcds007Fields.Names, preset.Values.Select(pair => pair.Key));
            Assert.Equal(Rcds007State.Evaluated, Run(Form([.. preset.Values.Select(pair => (pair.Key, new string?[] { pair.Value }))])).State);
        });
    }

    private static (string Name, string?[] Values)[] Valid() => [("reading", ["1"]), ("zero", ["0"]), ("compare", ["5"]), ("clock", ["1"])];

    private static Rcds007Evaluation Evaluate(string reading, string zero, string compare, string clock)
    {
        Rcds007Outcome outcome = Run(Form(("reading", [reading]), ("zero", [zero]), ("compare", [compare]), ("clock", [clock])));

        Assert.Equal(Rcds007State.Evaluated, outcome.State);
        return outcome.Evaluation!;
    }

    private static Rcds007Outcome Run(LaboratorySubmission form) => Rcds007Operation.Run(form, () => _request);

    private static LaboratorySubmission Form(params (string Name, string?[] Values)[] submitted) =>
        new(submitted.Select(field => KeyValuePair.Create<string, IReadOnlyList<string?>>(field.Name, field.Values)), Rcds007Fields.Names);

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Text(Rcds007Description description) => description.Term + ": " + string.Concat(description.Value.Select(run =>
        run.Position switch
        {
            LaboratoryTextPosition.Subscript => "_" + run.Text,
            LaboratoryTextPosition.Superscript => "^" + run.Text,
            LaboratoryTextPosition.Baseline => run.Text,
            _ => throw new ArgumentOutOfRangeException(nameof(description)),
        }));
}
