using RCDS.Core.Rcds002;

namespace RCDS.Core.Tests.Rcds002;

/// <summary>
/// Finite illustrations for the RCDS-002 bounded comparison with RCDS-003 (issue #163): Lemma F (the only finite fixed point of
/// G in C is the empty object), Lemma Z (C has no terminal object) and the failure witness for V3 and V5 at the object Y0. The
/// expected values were derived by hand in the record. Bounded enumerations illustrate the written lemmas; they prove neither.
/// </summary>
public sealed class Rcds003ComparisonTests
{
    // Y0 = ({•} ⇉ {0, 1}) with u(•) = 0, v(•) = 1; Y1 = (∅ ⇉ {•}).
    private static readonly IntervalDiagram _y0 = new(1, 2, [0], [1]);
    private static readonly IntervalDiagram _y1 = new(0, 1, [], []);

    [Fact]
    public void LemmaF_OnlyTheEmptyObjectCarriesAnInvertibleStructureMap()
    {
        int coalgebras = 0;
        var invertible = new List<FiniteCoalgebra>();
        foreach (IntervalDiagram carrier in IntervalDiagram.EnumerateAll(2, 4).Where(d => d.IsInC))
        {
            foreach (FiniteCoalgebra coalgebra in FiniteCoalgebra.EnumerateAll(carrier))
            {
                coalgebras++;
                bool bijective0 = coalgebra.Xi0.Distinct().Count() == carrier.Size0;
                bool bijective1 = coalgebra.Glued.Diagram.Size1 == carrier.Size1
                    && coalgebra.Xi1.Distinct().Count() == carrier.Size1;
                if (bijective0 && bijective1)
                {
                    invertible.Add(coalgebra);
                }
            }
        }

        Assert.Equal(5047, coalgebras);
        FiniteCoalgebra only = Assert.Single(invertible);
        Assert.Equal((0, 0), (only.Carrier.Size0, only.Carrier.Size1));
    }

    [Fact]
    public void LemmaZ_NoSmallObjectOfCReceivesExactlyOneMapFromBothTestObjects()
    {
        Assert.True(_y0.IsInC);
        Assert.True(_y1.IsInC);
        int objects = 0;
        foreach (IntervalDiagram z in IntervalDiagram.EnumerateAll(2, 4).Where(d => d.IsInC))
        {
            objects++;
            int fromY0 = GluingAndTensor.NaturalMaps(_y0, z).Count();
            int fromY1 = GluingAndTensor.NaturalMaps(_y1, z).Count();

            // Maps Y1 → Z are the functions {•} → Z1; maps Y0 → Z are the elements of Z0.
            Assert.Equal(z.Size1, fromY1);
            Assert.Equal(z.Size0, fromY0);
            Assert.False(fromY0 == 1 && fromY1 == 1);
        }

        Assert.Equal(49, objects);
    }

    [Fact]
    public void V3V5_GluingAtY0_DiffersFromTheCartesianSquare()
    {
        GluedObject glued = GluingAndTensor.Glue(_y0);

        // |G(Y0)1| = 2·2 − 1 = 3, while |Y0,1 × Y0,1| = 4.
        Assert.Equal(3, glued.Diagram.Size1);
        Assert.Equal(4, _y0.Size1 * _y0.Size1);

        // i_L(1) = i_R(0): the diagonal, the only natural candidate by Lemma N, would have to send this one element to both
        // (1, 1) and (0, 0), which are different pairs.
        Assert.Equal(glued.Left[1], glued.Right[0]);
    }
}
