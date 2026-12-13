namespace RCDS.Core.Rcds005;

/// <summary>An order counterexample: two input vectors and both of their finite D8 splits.</summary>
public sealed record OrderWitness(
    IReadOnlyList<int> Left,
    IReadOnlyList<int> Right,
    SplitVector SplitLeft,
    SplitVector SplitRight)
{
    /// <summary>Creates a witness from two input vectors, computing their splits.</summary>
    public static OrderWitness Create(IReadOnlyList<int> left, IReadOnlyList<int> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return new OrderWitness([.. left], [.. right], FiniteVectors.Split(left), FiniteVectors.Split(right));
    }
}
