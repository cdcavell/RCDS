using System.Globalization;
using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>
/// Exact rational number with a <see cref="BigInteger"/> numerator and a positive denominator, kept in lowest terms.
/// Used internally so that row reduction over the reals is exact for integer input matrices.
/// </summary>
internal readonly struct Rational : IEquatable<Rational>
{
    private Rational(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
        {
            throw new DivideByZeroException("A rational number cannot have a zero denominator.");
        }

        if (denominator.Sign < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        var divisor = BigInteger.GreatestCommonDivisor(numerator, denominator);
        if (!divisor.IsOne && !divisor.IsZero)
        {
            numerator /= divisor;
            denominator /= divisor;
        }

        Numerator = numerator;
        StoredDenominator = numerator.IsZero ? BigInteger.One : denominator;
    }

    public BigInteger Numerator { get; }

    // default(Rational) stores a zero denominator; read it as 1 so that the default value is zero.
    public BigInteger Denominator => StoredDenominator.IsZero ? BigInteger.One : StoredDenominator;

    private BigInteger StoredDenominator { get; }

    public bool IsZero => Numerator.IsZero;

    public static Rational Zero => new(BigInteger.Zero, BigInteger.One);

    public static Rational FromInteger(BigInteger value)
    {
        return new(value, BigInteger.One);
    }

    public static Rational operator +(Rational left, Rational right)
    {
        return new((left.Numerator * right.Denominator) + (right.Numerator * left.Denominator), left.Denominator * right.Denominator);
    }

    public static Rational operator -(Rational left, Rational right)
    {
        return new((left.Numerator * right.Denominator) - (right.Numerator * left.Denominator), left.Denominator * right.Denominator);
    }

    public static Rational operator *(Rational left, Rational right)
    {
        return new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);
    }

    public static Rational operator /(Rational left, Rational right)
    {
        return new(left.Numerator * right.Denominator, left.Denominator * right.Numerator);
    }

    public static bool operator ==(Rational left, Rational right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Rational left, Rational right)
    {
        return !left.Equals(right);
    }

    public bool Equals(Rational other)
    {
        return Numerator == other.Numerator && Denominator == other.Denominator;
    }

    public override bool Equals(object? obj)
    {
        return obj is Rational other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    public override string ToString()
    {
        return Denominator.IsOne
        ? Numerator.ToString(CultureInfo.InvariantCulture)
        : string.Create(CultureInfo.InvariantCulture, $"{Numerator}/{Denominator}");
    }
}
