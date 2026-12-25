using System.Globalization;
using System.Numerics;
using RCDS.Core.Rcds013;

namespace RCDS.Core.Rcds013Expansion;

/// <summary>
/// The ten summaries of Phase E5. Each is a function of the isomorphism type. Spectra are compared through integer
/// characteristic polynomials: two real symmetric matrices have the same eigenvalues with multiplicity exactly when these
/// agree, so no floating point is used.
/// </summary>
/// <param name="RelatedPairs">The number of related pairs.</param>
/// <param name="CoveringPairs">The number of covering pairs.</param>
/// <param name="Ideals">The number of sets that contain everything below their members, the empty set included.</param>
/// <param name="Height">The number of elements in a longest chain.</param>
/// <param name="Width">The number of elements in a largest antichain.</param>
/// <param name="Components">The number of components of the cover graph.</param>
/// <param name="Automorphisms">The number of renamings that leave the order unchanged.</param>
/// <param name="Profile">For each element the numbers of elements below and above it, sorted, without names.</param>
/// <param name="ComparabilitySpectrum">The characteristic polynomial of the comparability graph.</param>
/// <param name="CoverSpectrum">The characteristic polynomial of the undirected cover graph.</param>
public sealed record OrderSummary(
    int RelatedPairs,
    int CoveringPairs,
    int Ideals,
    int Height,
    int Width,
    int Components,
    int Automorphisms,
    string Profile,
    string ComparabilitySpectrum,
    string CoverSpectrum)
{
    /// <summary>Computes all ten summaries.</summary>
    public static OrderSummary Of(StrictOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        ulong covers = order.CoveringCode();
        return new OrderSummary(
            order.RelatedPairCount,
            BitOperations.PopCount(covers),
            Enumerable.Range(0, 1 << order.Size).Count(elements => IsIdeal(order, elements)),
            order.Height(),
            order.Width(),
            CoverGraph.ComponentCount(order.Size, covers),
            OrderTypes.Isomorphisms(order, order).Count(),
            ProfileOf(order),
            CharacteristicPolynomial(order.Size, order.Code, symmetric: true),
            CharacteristicPolynomial(order.Size, covers, symmetric: true));
    }

    /// <summary>The sorted list of below/above counts.</summary>
    public static string ProfileOf(StrictOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return string.Join(' ', Enumerable.Range(0, order.Size)
            .Select(u => (Below: BitOperations.PopCount((uint)order.DownSet(u)) - 1, Above: BitOperations.PopCount((uint)order.UpSet(u)) - 1))
            .Order()
            .Select(counts => string.Create(CultureInfo.InvariantCulture, $"{counts.Below}/{counts.Above}")));
    }

    /// <summary>
    /// The coefficients of the characteristic polynomial of the 0-1 matrix of a set of pairs, highest power first, by the
    /// Faddeev–LeVerrier recursion in integers. Every division is exact and overflow throws.
    /// </summary>
    /// <param name="size">The number of elements.</param>
    /// <param name="pairs">The pairs, as in <see cref="StrictOrder.Code"/>.</param>
    /// <param name="symmetric">Whether each pair also counts in the opposite direction.</param>
    public static string CharacteristicPolynomial(int size, ulong pairs, bool symmetric)
    {
        IReadOnlyList<ElementPair> edges = StrictOrder.PairsOf(size, pairs);
        long[][] matrix = Zero(size);
        foreach (ElementPair pair in edges)
        {
            matrix[pair.First][pair.Second] = 1;
            if (symmetric)
            {
                matrix[pair.Second][pair.First] = 1;
            }
        }

        long[] coefficients = new long[size + 1];
        coefficients[0] = 1;
        long[][] previous = Zero(size);
        for (int k = 1; k <= size; k++)
        {
            // M_k = A·M_(k−1) + c_(k−1)·I and c_k = −trace(A·M_k)/k.
            long[][] current = Multiply(matrix, previous);
            for (int i = 0; i < size; i++)
            {
                current[i][i] = checked(current[i][i] + coefficients[k - 1]);
            }

            long[][] product = Multiply(matrix, current);
            long trace = 0;
            for (int i = 0; i < size; i++)
            {
                trace = checked(trace + product[i][i]);
            }

            (long quotient, long remainder) = Math.DivRem(-trace, k);
            coefficients[k] = remainder == 0
                ? quotient
                : throw new InvalidOperationException("A division that must be exact left a remainder.");
            previous = current;
        }

        return string.Join(',', coefficients.Select(value => value.ToString(CultureInfo.InvariantCulture)));
    }

    private static bool IsIdeal(StrictOrder order, int elements)
    {
        for (int u = 0; u < order.Size; u++)
        {
            if ((elements & (1 << u)) != 0 && (order.DownSet(u) & ~elements) != 0)
            {
                return false;
            }
        }

        return true;
    }

    private static long[][] Zero(int size)
    {
        return [.. Enumerable.Range(0, size).Select(_ => new long[size])];
    }

    private static long[][] Multiply(long[][] left, long[][] right)
    {
        int size = left.Length;
        long[][] product = Zero(size);
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                for (int k = 0; k < size; k++)
                {
                    product[i][j] = checked(product[i][j] + (left[i][k] * right[k][j]));
                }
            }
        }

        return product;
    }
}
