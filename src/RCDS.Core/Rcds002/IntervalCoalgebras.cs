namespace RCDS.Core.Rcds002;

/// <summary>Which copy to choose when an element lands in the overlap of the two copies of <c>X1</c> in <c>G(X)1</c>.</summary>
public enum OverlapChoice
{
    /// <summary>Choose the first (left) copy, digit 0.</summary>
    Left,

    /// <summary>Choose the second (right) copy, digit 1.</summary>
    Right,
}

/// <summary>
/// An eventually periodic binary digit sequence <c>0.p₁…p_k (c₁…c_l)^∞</c> together with its exact value
/// <c>Σ dₙ 2^(−n)</c>. Digits are numbered from 1.
/// </summary>
/// <param name="Prefix">The preperiod digits.</param>
/// <param name="Cycle">The repeating digits (nonempty).</param>
public sealed record EventuallyPeriodicDigits(IReadOnlyList<int> Prefix, IReadOnlyList<int> Cycle)
{
    /// <summary>The exact value of the infinite digit sum, computed as a geometric series in exact arithmetic.</summary>
    public Fraction Value
    {
        get
        {
            Fraction prefixValue = Fraction.Zero;
            Fraction weight = Fraction.One;
            foreach (int digit in Prefix)
            {
                weight /= Fraction.FromInteger(2);
                prefixValue += Fraction.FromInteger(digit) * weight;
            }

            Fraction cycleInteger = Fraction.Zero;
            foreach (int digit in Cycle)
            {
                cycleInteger = (cycleInteger * Fraction.FromInteger(2)) + Fraction.FromInteger(digit);
            }

            // 0.(c₁…c_l)^∞ = C / (2^l − 1), shifted by the prefix weight 2^(−k).
            Fraction period = Fraction.FromInteger(System.Numerics.BigInteger.Pow(2, Cycle.Count) - 1);
            return prefixValue + (weight * cycleInteger / period);
        }
    }

    /// <summary>The first <paramref name="count"/> digits.</summary>
    /// <param name="count">How many digits.</param>
    /// <returns>The digits <c>d₁ … d_count</c>.</returns>
    public IReadOnlyList<int> Take(int count)
    {
        var digits = new List<int>(count);
        for (int n = 0; n < count; n++)
        {
            digits.Add(n < Prefix.Count ? Prefix[n] : Cycle[(n - Prefix.Count) % Cycle.Count]);
        }

        return digits;
    }
}

/// <summary>
/// A finite <c>G</c>-coalgebra <c>(X, ξ)</c> on an object <c>X</c> of <c>C</c>: <c>ξ0 : X0 → X0</c> and <c>ξ1 : X1 → G(X)1</c>,
/// where elements of <c>G(X)1</c> are the class labels of <see cref="GluingAndTensor.Glue"/>.
/// </summary>
/// <param name="Carrier">The object <c>X</c>.</param>
/// <param name="Glued">The glued object <c>G(X)</c>.</param>
/// <param name="Xi0">The component <c>ξ0</c>.</param>
/// <param name="Xi1">The component <c>ξ1</c>.</param>
public sealed record FiniteCoalgebra(IntervalDiagram Carrier, GluedObject Glued, IReadOnlyList<int> Xi0, IReadOnlyList<int> Xi1)
{
    /// <summary>Whether <c>ξ</c> is a map in <c>C</c>: <c>ξ1 ∘ u = iL ∘ u ∘ ξ0</c> and <c>ξ1 ∘ v = iR ∘ v ∘ ξ0</c>.</summary>
    public bool IsMapInC
    {
        get
        {
            if (Carrier is null || !Carrier.IsInC || Glued is null || Glued.Diagram is null
                || Glued.Left is null || Glued.Right is null)
            {
                return false;
            }

            // The record uses the canonical class labels of Glue(Carrier), not an arbitrary quotient.
            GluedObject expected = GluingAndTensor.Glue(Carrier);
            return Glued.Diagram.IsWellFormed && Glued.Diagram.Size0 == expected.Diagram.Size0
                && Glued.Diagram.Size1 == expected.Diagram.Size1
                && Glued.Diagram.U.SequenceEqual(expected.Diagram.U) && Glued.Diagram.V.SequenceEqual(expected.Diagram.V)
                && Glued.Left.SequenceEqual(expected.Left) && Glued.Right.SequenceEqual(expected.Right)
                && new DiagramMap(Xi0, Xi1).IsNatural(Carrier, Glued.Diagram);
        }
    }

    /// <summary>
    /// Whether <c>ξ</c> is invertible in <c>C</c>, that is whether <c>(X, ξ)</c> is a fixed point of <c>G</c>: <c>ξ0</c> is a bijection of
    /// <c>X0</c> and <c>ξ1</c> a bijection <c>X1 → G(X)1</c>. Defined only for a well-formed map in <c>C</c> (<see cref="IsMapInC"/>). A
    /// bijective map in <c>C</c> has an inverse that is again a map in <c>C</c>, because both squares can be inverted componentwise.
    /// </summary>
    /// <exception cref="InvalidOperationException">The coalgebra is not a well-formed map in <c>C</c>.</exception>
    public bool IsInvertible
    {
        get
        {
            return !IsMapInC
                ? throw new InvalidOperationException("Invertibility is defined only for a well-formed map in C.")
                : Xi0.Distinct().Count() == Carrier.Size0
                    && Glued.Diagram.Size1 == Carrier.Size1
                    && Xi1.Distinct().Count() == Carrier.Size1;
        }
    }

    /// <summary>All representations <c>ξ1(x) = i_d(y)</c>, as pairs (digit <c>d</c>, element <c>y</c>).</summary>
    /// <param name="x">An element of <c>X1</c>.</param>
    /// <returns>One or two representations.</returns>
    public IReadOnlyList<(int Digit, int Next)> Representations(int x)
    {
        var result = new List<(int, int)>();
        for (int y = 0; y < Carrier.Size1; y++)
        {
            if (Glued.Left[y] == Xi1[x])
            {
                result.Add((0, y));
            }
        }

        for (int y = 0; y < Carrier.Size1; y++)
        {
            if (Glued.Right[y] == Xi1[x])
            {
                result.Add((1, y));
            }
        }

        return result;
    }

    /// <summary>Enumerates every coalgebra structure on a finite object of <c>C</c>.</summary>
    /// <param name="carrier">An object of <c>C</c>.</param>
    /// <returns>All <c>ξ</c> that are maps <c>X → G(X)</c> in <c>C</c>.</returns>
    public static IEnumerable<FiniteCoalgebra> EnumerateAll(IntervalDiagram carrier)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        if (!carrier.IsInC)
        {
            throw new ArgumentException("The carrier must be an object of C.", nameof(carrier));
        }

        GluedObject glued = GluingAndTensor.Glue(carrier);
        foreach (int[] xi0 in FiniteFunctions.All(carrier.Size0, carrier.Size0))
        {
            foreach (int[] xi1 in FiniteFunctions.All(carrier.Size1, glued.Diagram.Size1))
            {
                var coalgebra = new FiniteCoalgebra(carrier, glued, xi0, xi1);
                // The carrier and glued object were validated above; only the generated map needs checking.
                if (new DiagramMap(xi0, xi1).IsNatural(carrier, glued.Diagram))
                {
                    yield return coalgebra;
                }
            }
        }
    }
}

/// <summary>
/// Finite illustrations for obligations G4 and G5 of the RCDS-002 record: the digit map of Theorem 2.1's proof sketch (p. 12) on
/// finite coalgebras and on rational points of <c>(I, ι)</c>, in exact arithmetic. They illustrate the written argument; a finite
/// coalgebra or a rational input is never a proof of terminality.
/// </summary>
public static class IntervalCoalgebras
{
    /// <summary>
    /// The digit sequence of <c>x</c> obtained by iterating <c>ξ1</c> and reading which copy each iterate lies in, resolving every
    /// overlap by <paramref name="choice"/>. On a finite carrier the state sequence is eventually periodic.
    /// </summary>
    /// <param name="coalgebra">A finite coalgebra.</param>
    /// <param name="x">The starting element of <c>X1</c>.</param>
    /// <param name="choice">How to resolve overlaps.</param>
    /// <returns>The eventually periodic digits.</returns>
    public static EventuallyPeriodicDigits Digits(FiniteCoalgebra coalgebra, int x, OverlapChoice choice)
    {
        ArgumentNullException.ThrowIfNull(coalgebra);
        if (!coalgebra.IsMapInC)
        {
            throw new ArgumentException("The coalgebra must be a well-formed map in C.", nameof(coalgebra));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(x, coalgebra.Carrier.Size1);
        return Enum.IsDefined(choice)
            ? DigitsCore(coalgebra, x, choice)
            : throw new ArgumentOutOfRangeException(nameof(choice));
    }

    private static EventuallyPeriodicDigits DigitsCore(FiniteCoalgebra coalgebra, int x, OverlapChoice choice)
    {
        var firstSeen = new Dictionary<int, int>();
        var digits = new List<int>();
        int state = x;
        while (!firstSeen.ContainsKey(state))
        {
            firstSeen[state] = digits.Count;
            IReadOnlyList<(int Digit, int Next)> options = coalgebra.Representations(state);
            (int digit, int next) = choice == OverlapChoice.Left ? options[0] : options[^1];
            digits.Add(digit);
            state = next;
        }

        int start = firstSeen[state];
        return new EventuallyPeriodicDigits(digits.Take(start).ToArray(), digits.Skip(start).ToArray());
    }

    /// <summary>
    /// Checks that the digit map <c>f1(x) = Σ dₙ 2^(−n)</c> is independent of the overlap choice and is a coalgebra morphism into
    /// <c>(I, ι)</c>: <c>f1(u a) = 0</c>, <c>f1(v a) = 1</c>, and <c>2 f1(x) = d + f1(y)</c> for <b>every</b> representation
    /// <c>ξ1(x) = i_d(y)</c> (the coalgebra square under convention C-2).
    /// </summary>
    /// <param name="coalgebra">A finite coalgebra.</param>
    /// <returns>The values of <c>f1</c> and whether all conditions hold.</returns>
    public static (bool ChoiceIndependent, bool IsMorphism, IReadOnlyList<Fraction> Values) CheckDigitMap(FiniteCoalgebra coalgebra)
    {
        ArgumentNullException.ThrowIfNull(coalgebra);
        if (!coalgebra.IsMapInC)
        {
            throw new ArgumentException("The coalgebra must be a well-formed map in C.", nameof(coalgebra));
        }

        int n1 = coalgebra.Carrier.Size1;
        var values = new Fraction[n1];
        bool independent = true;
        for (int x = 0; x < n1; x++)
        {
            values[x] = DigitsCore(coalgebra, x, OverlapChoice.Left).Value;
            independent &= DigitsCore(coalgebra, x, OverlapChoice.Right).Value == values[x];
        }

        bool morphism = true;
        for (int a = 0; a < coalgebra.Carrier.Size0; a++)
        {
            morphism &= values[coalgebra.Carrier.U[a]] == Fraction.Zero && values[coalgebra.Carrier.V[a]] == Fraction.One;
        }

        Fraction two = Fraction.FromInteger(2);
        for (int x = 0; x < n1; x++)
        {
            foreach ((int digit, int next) in coalgebra.Representations(x))
            {
                morphism &= two * values[x] == Fraction.FromInteger(digit) + values[next];
            }
        }

        return (independent, morphism, values);
    }

    /// <summary>
    /// The digit sequence of a rational <c>t ∈ [0, 1]</c> under the structure map <c>ι</c> of <c>(I, ι)</c> (convention C-2):
    /// <c>ι1(t) = 2t ∈ [0, 2]</c> lies in the first copy as <c>2t</c> when <c>2t ≤ 1</c> and in the second as <c>2t − 1</c> when
    /// <c>2t ≥ 1</c>; at <c>2t = 1</c> both hold and <paramref name="choice"/> decides. Rational orbits are eventually periodic.
    /// </summary>
    /// <param name="t">A rational number in <c>[0, 1]</c>.</param>
    /// <param name="choice">How to resolve the overlap.</param>
    /// <returns>The eventually periodic digits.</returns>
    public static EventuallyPeriodicDigits UnitIntervalDigits(Fraction t, OverlapChoice choice)
    {
        if (t < Fraction.Zero || t > Fraction.One)
        {
            throw new ArgumentOutOfRangeException(nameof(t), "The input must lie in [0, 1].");
        }

        if (!Enum.IsDefined(choice))
        {
            throw new ArgumentOutOfRangeException(nameof(choice));
        }

        var firstSeen = new Dictionary<Fraction, int>();
        var digits = new List<int>();
        Fraction state = t;
        Fraction two = Fraction.FromInteger(2);
        while (!firstSeen.ContainsKey(state))
        {
            firstSeen[state] = digits.Count;
            Fraction doubled = two * state;
            bool inLeft = doubled <= Fraction.One;
            bool inRight = doubled >= Fraction.One;
            bool takeLeft = inLeft && (!inRight || choice == OverlapChoice.Left);
            digits.Add(takeLeft ? 0 : 1);
            state = takeLeft ? doubled : doubled - Fraction.One;
        }

        int start = firstSeen[state];
        return new EventuallyPeriodicDigits(digits.Take(start).ToArray(), digits.Skip(start).ToArray());
    }
}
