using System.Numerics;

namespace RCDS.Core.Rcds013;

/// <summary>
/// The named reading <c>O_H</c> of D8 and D11: the elements at or before a declared set of marked elements, with the
/// inherited order. A mark is an external choice and "observer" means a marked element, nothing more. This is not a
/// Cauchy or event horizon.
/// </summary>
/// <param name="Size">The size of the carrier, which a decoder knows under the named convention.</param>
/// <param name="Marks">The marked elements <c>H</c>, as a bit set of elements.</param>
/// <param name="Visible">The set <c>↓H</c>, as a bit set of elements.</param>
/// <param name="RelationCode">The related pairs inside <c>↓H</c>, as a <see cref="StrictOrder.Code"/>.</param>
public readonly record struct HorizonReading(int Size, int Marks, int Visible, ulong RelationCode)
{
    /// <summary>The elements outside the horizon, as a bit set of elements.</summary>
    public int Hidden => ((1 << Size) - 1) & ~Visible;

    /// <summary>Reads a structure from a nonempty family of marked elements.</summary>
    /// <param name="structure">The structure that is read.</param>
    /// <param name="marks">The marked elements, as a nonempty bit set of elements.</param>
    public static HorizonReading Read(StrictOrder structure, int marks)
    {
        ArgumentNullException.ThrowIfNull(structure);
        ArgumentOutOfRangeException.ThrowIfLessThan(marks, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(marks, 1 << structure.Size);
        int visible = 0;
        for (int rest = marks; rest != 0; rest &= rest - 1)
        {
            visible |= structure.DownSet(BitOperations.TrailingZeroCount(rest));
        }

        ulong inside = 0;
        for (int u = 0; u < structure.Size; u++)
        {
            for (int v = 0; v < structure.Size; v++)
            {
                if ((visible & (1 << u)) != 0 && (visible & (1 << v)) != 0)
                {
                    inside |= StrictOrder.Bit(structure.Size, u, v);
                }
            }
        }

        return new HorizonReading(structure.Size, marks, visible, structure.Code & inside);
    }

    /// <summary>Reads a structure from one marked element, <c>O_h</c>.</summary>
    public static HorizonReading ReadFrom(StrictOrder structure, int mark)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mark);
        return Read(structure, 1 << mark);
    }

    /// <summary>
    /// The reading up to renaming: the visible order, the marks inside it and the number of visible elements, minimized
    /// over all renamings of the carrier.
    /// </summary>
    public (int VisibleCount, ulong Relation, int Marks) Unnamed()
    {
        (int VisibleCount, ulong Relation, int Marks) smallest = (int.MaxValue, ulong.MaxValue, int.MaxValue);
        foreach (int[] image in Permutations.All(Size))
        {
            ulong relation = 0;
            foreach (ElementPair pair in StrictOrder.PairsOf(Size, RelationCode))
            {
                relation |= StrictOrder.Bit(Size, image[pair.First], image[pair.Second]);
            }

            int marks = 0;
            for (int h = 0; h < Size; h++)
            {
                if ((Marks & (1 << h)) != 0)
                {
                    marks |= 1 << image[h];
                }
            }

            (int VisibleCount, ulong Relation, int Marks) candidate = (BitOperations.PopCount((uint)Visible), relation, marks);
            if (candidate.CompareTo(smallest) < 0)
            {
                smallest = candidate;
            }
        }

        return smallest;
    }
}
