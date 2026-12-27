namespace RCDS.Laboratory.Shared;

/// <summary>What an RCDS-007 result does and does not show.</summary>
public static class Rcds007Scope
{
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
