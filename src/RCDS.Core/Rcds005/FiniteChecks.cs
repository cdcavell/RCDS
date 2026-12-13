namespace RCDS.Core.Rcds005;

/// <summary>
/// Deterministic finite sanity checks for RCDS-005 obligations P1 to P3, P5 and P6, ported to C# under issue #46
/// from the Python artifact of issue #20 (pinned at commit 66354de3156adbc3e234f148f45c4a11f00b33f0).
/// </summary>
/// <remarks>
/// The checks illustrate finite truncations only. They neither prove nor verify any infinite-dimensional claim in
/// RCDS-005. Inputs are every vector in <c>{-1, 0, 1}^N</c> for each N from 0 through <see cref="MaxDimension"/>,
/// enumerated exhaustively; no randomness is used. A missing identity, equivalence, collision or expected
/// counterexample throws <see cref="FiniteCheckFailedException"/>.
/// </remarks>
public static class FiniteChecks
{
    /// <summary>The largest dimension checked; dimensions 0 through this value are all checked.</summary>
    public const int MaxDimension = 6;

    /// <summary>Runs the fixed exhaustive checks and returns the report.</summary>
    /// <exception cref="FiniteCheckFailedException">A required check failed or an expected witness is missing.</exception>
    public static FiniteChecksReport Run()
    {
        int vectorCases = 0;
        int productCases = 0;
        int coordinatewisePairCases = 0;
        int prefixCollisionCases = 0;
        int properCoordinateSubsetCases = 0;
        int maxExactNormSquaredDifference = 0;
        OrderWitness? lexicographicPreservationWitness = null;
        OrderWitness? lexicographicReflectionWitness = null;

        for (int dimension = 0; dimension <= MaxDimension; dimension++)
        {
            List<int[]> vectors = [.. FiniteVectors.Enumerate(dimension)];
            vectorCases += vectors.Count;

            foreach (int[] vector in vectors)
            {
                SplitVector split = FiniteVectors.Split(vector);

                // P1 (trivial finite illustration): the split has the D8 component lengths.
                if (split.Even.Count != (dimension + 1) / 2 || split.Odd.Count != dimension / 2)
                {
                    throw new FiniteCheckFailedException("P1 finite split length check failed");
                }

                // P2: the D3 Euclidean direct-sum norm identity, in exact integers.
                int residual = Math.Abs(
                    FiniteVectors.NormSquared(vector)
                    - FiniteVectors.NormSquared(split.Even)
                    - FiniteVectors.NormSquared(split.Odd));
                maxExactNormSquaredDifference = Math.Max(maxExactNormSquaredDifference, residual);
                if (residual != 0)
                {
                    throw new FiniteCheckFailedException("P2 finite norm-squared identity failed");
                }

                // P3, domain side: J_N(u_N(x)) = x.
                if (!FiniteVectors.Interleave(split.Even, split.Odd).SequenceEqual(vector))
                {
                    throw new FiniteCheckFailedException("P3 finite domain round trip failed");
                }
            }

            // P3, product side: u_N(J_N(y, z)) = (y, z) on matched component lengths.
            int evenDimension = (dimension + 1) / 2;
            int oddDimension = dimension / 2;
            foreach (int[] even in FiniteVectors.Enumerate(evenDimension))
            {
                foreach (int[] odd in FiniteVectors.Enumerate(oddDimension))
                {
                    productCases++;
                    SplitVector roundTrip = FiniteVectors.Split(FiniteVectors.Interleave(even, odd));
                    if (!roundTrip.Even.SequenceEqual(even) || !roundTrip.Odd.SequenceEqual(odd))
                    {
                        throw new FiniteCheckFailedException("P3 finite product round trip failed");
                    }
                }
            }

            // P5: exhaustive order checks on the fixed alphabet.
            foreach (int[] left in vectors)
            {
                SplitVector splitLeft = FiniteVectors.Split(left);
                foreach (int[] right in vectors)
                {
                    SplitVector splitRight = FiniteVectors.Split(right);

                    coordinatewisePairCases++;
                    bool inputOrder = FiniteVectors.CoordinatewiseLessOrEqual(left, right);
                    bool splitOrder = FiniteVectors.ProductCoordinatewiseLessOrEqual(splitLeft, splitRight);
                    if (inputOrder != splitOrder)
                    {
                        throw new FiniteCheckFailedException("P5 coordinatewise equivalence failed");
                    }

                    bool inputLexOrder = FiniteVectors.LexicographicLessOrEqual(left, right);
                    bool splitLexOrder = FiniteVectors.ProductLexicographicLessOrEqual(splitLeft, splitRight);
                    if (inputLexOrder && !splitLexOrder && lexicographicPreservationWitness is null)
                    {
                        lexicographicPreservationWitness = OrderWitness.Create(left, right);
                    }

                    if (splitLexOrder && !inputLexOrder && lexicographicReflectionWitness is null)
                    {
                        lexicographicReflectionWitness = OrderWitness.Create(left, right);
                    }
                }
            }

            // P6: every proper prefix loses a coordinate in finite dimension.
            int[] zero = new int[dimension];
            for (int prefixLength = 0; prefixLength < dimension; prefixLength++)
            {
                int[] prefix = [.. Enumerable.Range(0, prefixLength)];
                int[] witness = FiniteVectors.UnitVector(dimension, prefixLength);
                if (!FiniteVectors.Restrict(zero, prefix).SequenceEqual(FiniteVectors.Restrict(witness, prefix)))
                {
                    throw new FiniteCheckFailedException("P6 prefix collision check failed");
                }

                prefixCollisionCases++;
            }

            // P6: every proper coordinate subfamily has an explicit collision.
            for (int subsetSize = 0; subsetSize < dimension; subsetSize++)
            {
                foreach (int[] indices in FiniteVectors.Combinations(dimension, subsetSize))
                {
                    int omitted = Enumerable.Range(0, dimension).First(index => !indices.Contains(index));
                    int[] witness = FiniteVectors.UnitVector(dimension, omitted);
                    if (!FiniteVectors.Restrict(zero, indices).SequenceEqual(FiniteVectors.Restrict(witness, indices)))
                    {
                        throw new FiniteCheckFailedException("P6 coordinate-subfamily collision check failed");
                    }

                    properCoordinateSubsetCases++;
                }
            }

            // The full finite family recovers R^N; this is a boundary, not evidence that a fixed finite family
            // recovers an infinite sequence.
            int[] allIndices = [.. Enumerable.Range(0, dimension)];
            HashSet<string> observed = [.. vectors.Select(vector => string.Join(',', FiniteVectors.Restrict(vector, allIndices)))];
            if (observed.Count != vectors.Count)
            {
                throw new FiniteCheckFailedException("P6 full finite coordinate family was not injective");
            }
        }

        return new FiniteChecksReport(
            VectorCases: vectorCases,
            MaxExactNormSquaredDifference: maxExactNormSquaredDifference,
            ProductRoundTripCases: productCases,
            CoordinatewiseOrderPairCases: coordinatewisePairCases,
            LexicographicPreservationCounterexample: lexicographicPreservationWitness
                ?? throw new FiniteCheckFailedException(
                    "P5 search found no lexicographic preservation counterexample"),
            LexicographicReflectionCounterexample: lexicographicReflectionWitness
                ?? throw new FiniteCheckFailedException(
                    "P5 search found no lexicographic reflection counterexample"),
            ProperPrefixCollisionCases: prefixCollisionCases,
            ProperCoordinateSubfamilyCollisionCases: properCoordinateSubsetCases,
            FullFiniteCoordinateFamilyInjectiveDimensions: MaxDimension + 1);
    }
}
