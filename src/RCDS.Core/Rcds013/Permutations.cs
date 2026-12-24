using System.Collections.Concurrent;

namespace RCDS.Core.Rcds013;

/// <summary>All bijections of <c>{0, …, n−1}</c>, listed once per size.</summary>
internal static class Permutations
{
    private static readonly ConcurrentDictionary<int, int[][]> _bySize = new();

    /// <summary>The <c>n!</c> bijections as index maps, in lexicographic order.</summary>
    public static IReadOnlyList<int[]> All(int size)
    {
        return _bySize.GetOrAdd(size, static n =>
        {
            List<int[]> found = [];
            Extend(new int[n], 0, 0, found);
            return [.. found];
        });
    }

    private static void Extend(int[] image, int next, int used, List<int[]> found)
    {
        if (next == image.Length)
        {
            found.Add([.. image]);
            return;
        }

        for (int candidate = 0; candidate < image.Length; candidate++)
        {
            if ((used & (1 << candidate)) == 0)
            {
                image[next] = candidate;
                Extend(image, next + 1, used | (1 << candidate), found);
            }
        }
    }
}
