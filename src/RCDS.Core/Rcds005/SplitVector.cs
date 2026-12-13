namespace RCDS.Core.Rcds005;

/// <summary>The two components of the finite D8 split <c>u_N(x) = (E_N(x), O_N(x))</c>.</summary>
/// <param name="Even">Coordinates 0, 2, 4, ... of the input.</param>
/// <param name="Odd">Coordinates 1, 3, 5, ... of the input.</param>
public sealed record SplitVector(IReadOnlyList<int> Even, IReadOnlyList<int> Odd);
