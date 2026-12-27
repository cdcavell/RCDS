using System.Globalization;

namespace RCDS.Core.Rcds007;

/// <summary>An exact reduced rational used by the bounded RCDS-007 specimen.</summary>
public readonly record struct Rcds007Fraction
{
    /// <summary>Initializes a reduced fraction.</summary>
    public Rcds007Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException();
        }

        int sign = denominator < 0 ? -1 : 1;
        int divisor = GreatestCommonDivisor(Math.Abs(numerator), Math.Abs(denominator));
        Numerator = sign * numerator / divisor;
        Denominator = Math.Abs(denominator) / divisor;
    }

    /// <summary>Gets the numerator.</summary>
    public int Numerator { get; }

    /// <summary>Gets the positive denominator.</summary>
    public int Denominator { get; }

    /// <inheritdoc />
    public override string ToString() => Denominator == 1
        ? Numerator.ToString(CultureInfo.InvariantCulture)
        : string.Create(CultureInfo.InvariantCulture, $"{Numerator}/{Denominator}");

    private static int GreatestCommonDivisor(int left, int right)
    {
        while (right != 0)
        {
            (left, right) = (right, left % right);
        }

        return left == 0 ? 1 : left;
    }
}
