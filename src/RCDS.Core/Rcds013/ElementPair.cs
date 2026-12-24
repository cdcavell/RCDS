using System.Globalization;

namespace RCDS.Core.Rcds013;

/// <summary>
/// An ordered pair of element indices. It is used for a related pair "<c>First</c> precedes <c>Second</c>" and for an
/// outcome token (D2 of the RCDS-013 planning packet), which reads "<c>First</c> is realized as preceding <c>Second</c>".
/// </summary>
/// <param name="First">The first entry, written <c>x</c> in the packet.</param>
/// <param name="Second">The second entry, written <c>y</c> in the packet.</param>
public readonly record struct ElementPair(int First, int Second)
{
    /// <inheritdoc />
    public override string ToString()
    {
        return string.Create(CultureInfo.InvariantCulture, $"({First},{Second})");
    }
}
