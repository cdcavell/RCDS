namespace RCDS.Laboratory.Shared;

/// <summary>What an RCDS-007 result does and does not show.</summary>
public static class Rcds007Scope
{
    /// <summary>The introduction shown before the form, which says what is supplied and what is not derived.</summary>
    public const string Introduction =
        "Evaluate the one declared Page–Wootters spin-1/2 instance at exact quarter turns. The clock parameter, its orientation, "
        + "the clock/rest split and the zero state are supplied inputs. The page does not derive a before/after relation or global time.";

    /// <summary>The interpretation boundary shown with every result.</summary>
    public const string InterpretationBoundary =
        "the calculation uses the supplied integer ordering of k and the supplied sign of tau. Cyclic projectors do not define a single global linear order (O3/O4).";

    /// <summary>Gets the limitations of the specimen, in display order.</summary>
    public static IReadOnlyList<string> Limitations { get; } =
    [
        "The controls sample only exact multiples of pi/2 in one fixed two-spin model; they do not prove the continuous identity.",
        "The projector repeats after four quarter turns (2 pi/omega); the spinor changes sign there and repeats after eight quarter turns (4 pi/omega).",
        "The result is a provisional, AI-assisted computational illustration pending independent review under issue #204. It is not physical validation, an arrow of time or an order-free derivation.",
    ];
}
