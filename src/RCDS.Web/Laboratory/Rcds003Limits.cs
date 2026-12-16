namespace RCDS.Web.Laboratory;

/// <summary>
/// Input bounds for the RCDS-003 fixed-point explorer (laboratory Stage 4, issue #105). Every bound is checked while
/// parsing, before any function is constructed or any enumeration runs.
/// </summary>
/// <remarks>
/// <para>Finite carriers have at most <see cref="MaxCarrierSize"/> elements, so <c>P(X)</c> has at most 16 elements,
/// a morphism census enumerates at most <c>4^4 = 256</c> functions and the fixed-point census at most
/// <c>(4²)^4 = 65,536</c> functions. These bounds match <c>RCDS.Core.Rcds003</c>, which enforces them again.</para>
/// <para>The Cantor pairing uses exact <see cref="System.Numerics.BigInteger"/> arithmetic; the bounds below only
/// keep requests and tables small.</para>
/// </remarks>
public static class Rcds003Limits
{
    /// <summary>The largest accepted size of a finite carrier. Accepted sizes are 0 through this value.</summary>
    public const int MaxCarrierSize = 4;

    /// <summary>The largest accepted natural number <c>N</c> decoded by the inverse Cantor pairing.</summary>
    public const long MaxPairingNumber = 1_000_000_000_000;

    /// <summary>The largest accepted component of a pair <c>(m, n)</c> encoded by the Cantor pairing.</summary>
    public const long MaxPairingComponent = 1_000_000;

    /// <summary>The largest accepted bound <c>K</c> of the tabulated range <c>0, ..., K</c>.</summary>
    public const int MaxTableBound = 30;
}
