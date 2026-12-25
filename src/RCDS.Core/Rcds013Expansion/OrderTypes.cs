using System.Numerics;
using RCDS.Core.Rcds013;

namespace RCDS.Core.Rcds013Expansion;

/// <summary>Orders and steps up to renaming (TD6), by complete enumeration on small carriers.</summary>
public static class OrderTypes
{
    /// <summary>The largest carrier for which every isomorphism type is listed.</summary>
    public const int MaxSize = 7;

    /// <summary>
    /// One order of each isomorphism type. Every order arises from one with fewer elements by adding a maximal element above
    /// a set that contains everything below its members, so all such extensions are formed and compared.
    /// </summary>
    public static IReadOnlyList<StrictOrder> All(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MaxSize);
        IReadOnlyList<StrictOrder> types = [StrictOrder.WithoutRelations(1)];
        for (int n = 2; n <= size; n++)
        {
            Dictionary<string, List<StrictOrder>> found = [];
            foreach (StrictOrder extension in types.SelectMany(WithNewMaximalElement))
            {
                string profile = OrderSummary.ProfileOf(extension);
                if (!found.TryGetValue(profile, out List<StrictOrder>? sameProfile))
                {
                    found[profile] = sameProfile = [];
                }

                if (!sameProfile.Any(other => AreIsomorphic(other, extension)))
                {
                    sameProfile.Add(extension);
                }
            }

            types = [.. found.Values.SelectMany(orders => orders)];
        }

        return types;
    }

    /// <summary>Whether some renaming carries one order to the other.</summary>
    public static bool AreIsomorphic(StrictOrder first, StrictOrder second)
    {
        return Isomorphisms(first, second).Any();
    }

    /// <summary>Every renaming that carries <paramref name="first"/> to <paramref name="second"/>, found by backtracking.</summary>
    public static IEnumerable<IReadOnlyList<int>> Isomorphisms(StrictOrder first, StrictOrder second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return first.Size == second.Size && first.RelatedPairCount == second.RelatedPairCount
            ? Enumerate()
            : [];

        IEnumerable<IReadOnlyList<int>> Enumerate()
        {
            // Each traversal needs its own mutable partial permutation.
            foreach (IReadOnlyList<int> image in Extend(first, second, new int[first.Size], 0, 0))
            {
                yield return image;
            }
        }
    }

    /// <summary>
    /// The smallest form of a start with its token over all renamings. Two steps on carriers of the same size have the same
    /// event type (Phase E2) exactly when their forms are equal. Unused entries are zero.
    /// </summary>
    public static (ulong Start, ulong Removed, ulong Inserted) EventType(StrictOrder start, StepToken token)
    {
        ArgumentNullException.ThrowIfNull(start);
        (ulong, ulong, ulong) smallest = (ulong.MaxValue, ulong.MaxValue, ulong.MaxValue);
        foreach (int[] image in Permutations.All(start.Size))
        {
            (ulong, ulong, ulong) candidate = (
                start.Rename(image).Code,
                token.IsWait ? 0 : Renamed(image, token.Removed),
                token.Inserted is { } inserted ? Renamed(image, inserted) : 0);
            if (candidate.CompareTo(smallest) < 0)
            {
                smallest = candidate;
            }
        }

        return smallest;
    }

    private static ulong Renamed(int[] image, ElementPair pair)
    {
        return StrictOrder.Bit(image.Length, image[pair.First], image[pair.Second]);
    }

    private static IEnumerable<StrictOrder> WithNewMaximalElement(StrictOrder order)
    {
        int size = order.Size + 1;
        ElementPair[] pairs = [.. order.RelatedPairs()];
        for (int below = 0; below < 1 << order.Size; below++)
        {
            ElementPair[] added =
            [
                .. Enumerable.Range(0, order.Size).Where(u => (below & (1 << u)) != 0).Select(u => new ElementPair(u, order.Size)),
            ];
            if (StrictOrder.FromCode(size, StrictOrder.CodeOf(size, [.. pairs, .. added])) is { } extension)
            {
                yield return extension;
            }
        }
    }

    private static IEnumerable<IReadOnlyList<int>> Extend(StrictOrder first, StrictOrder second, int[] image, int next, int used)
    {
        if (next == first.Size)
        {
            yield return [.. image];
            yield break;
        }

        for (int candidate = 0; candidate < first.Size; candidate++)
        {
            if ((used & (1 << candidate)) != 0
                || BitOperations.PopCount((uint)first.DownSet(next)) != BitOperations.PopCount((uint)second.DownSet(candidate))
                || BitOperations.PopCount((uint)first.UpSet(next)) != BitOperations.PopCount((uint)second.UpSet(candidate)))
            {
                continue;
            }

            bool agrees = true;
            for (int u = 0; u < next && agrees; u++)
            {
                agrees = first.Precedes(u, next) == second.Precedes(image[u], candidate)
                    && first.Precedes(next, u) == second.Precedes(candidate, image[u]);
            }

            if (agrees)
            {
                image[next] = candidate;
                foreach (IReadOnlyList<int> complete in Extend(first, second, image, next + 1, used | (1 << candidate)))
                {
                    yield return complete;
                }
            }
        }
    }
}
