using System.Globalization;
using System.Numerics;

namespace RCDS.Core.Rcds002;

/// <summary>
/// Exact rational number with a <see cref="BigInteger"/> numerator and a positive denominator, kept in lowest terms.
/// Used by the RCDS-002 finite checks so that every enclosure and digit value is compared exactly, never in floating point.
/// </summary>
public readonly struct Fraction : IEquatable<Fraction>, IComparable<Fraction>
{
    /// <summary>Creates the fraction <paramref name="numerator"/>/<paramref name="denominator"/> in lowest terms.</summary>
    /// <param name="numerator">The numerator.</param>
    /// <param name="denominator">The denominator; must be nonzero.</param>
    public Fraction(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
        {
            throw new DivideByZeroException("A fraction cannot have a zero denominator.");
        }

        if (denominator.Sign < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        BigInteger divisor = BigInteger.GreatestCommonDivisor(numerator, denominator);
        if (!divisor.IsZero && !divisor.IsOne)
        {
            numerator /= divisor;
            denominator /= divisor;
        }

        Numerator = numerator;
        StoredDenominator = numerator.IsZero ? BigInteger.One : denominator;
    }

    /// <summary>The numerator in lowest terms.</summary>
    public BigInteger Numerator { get; }

    /// <summary>The positive denominator in lowest terms (1 for <c>default</c>).</summary>
    public BigInteger Denominator => StoredDenominator.IsZero ? BigInteger.One : StoredDenominator;

    // default(Fraction) stores a zero denominator; read it as 1 so that the default value is zero.
    private BigInteger StoredDenominator { get; }

    /// <summary>The value 0.</summary>
    public static Fraction Zero => new(BigInteger.Zero, BigInteger.One);

    /// <summary>The value 1.</summary>
    public static Fraction One => new(BigInteger.One, BigInteger.One);

    /// <summary>The value 1/2.</summary>
    public static Fraction Half => new(BigInteger.One, new BigInteger(2));

    /// <summary>Whether the denominator in lowest terms is a power of two, that is, whether the value is dyadic.</summary>
    public bool IsDyadic => (Denominator & (Denominator - BigInteger.One)).IsZero;

    /// <summary>Creates an integer-valued fraction.</summary>
    /// <param name="value">The integer.</param>
    /// <returns>The fraction <paramref name="value"/>/1.</returns>
    public static Fraction FromInteger(BigInteger value)
    {
        return new(value, BigInteger.One);
    }

    public static Fraction operator +(Fraction left, Fraction right)
    {
        return new((left.Numerator * right.Denominator) + (right.Numerator * left.Denominator), left.Denominator * right.Denominator);
    }

    public static Fraction operator -(Fraction left, Fraction right)
    {
        return new((left.Numerator * right.Denominator) - (right.Numerator * left.Denominator), left.Denominator * right.Denominator);
    }

    public static Fraction operator *(Fraction left, Fraction right)
    {
        return new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);
    }

    public static Fraction operator /(Fraction left, Fraction right)
    {
        return new(left.Numerator * right.Denominator, left.Denominator * right.Numerator);
    }

    public static bool operator ==(Fraction left, Fraction right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Fraction left, Fraction right)
    {
        return !left.Equals(right);
    }

    public static bool operator <(Fraction left, Fraction right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(Fraction left, Fraction right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(Fraction left, Fraction right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(Fraction left, Fraction right)
    {
        return left.CompareTo(right) >= 0;
    }

    /// <inheritdoc />
    public int CompareTo(Fraction other)
    {
        return (Numerator * other.Denominator).CompareTo(other.Numerator * Denominator);
    }

    /// <inheritdoc />
    public bool Equals(Fraction other)
    {
        return Numerator == other.Numerator && Denominator == other.Denominator;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is Fraction other && Equals(other);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Denominator.IsOne
            ? Numerator.ToString(CultureInfo.InvariantCulture)
            : string.Create(CultureInfo.InvariantCulture, $"{Numerator}/{Denominator}");
    }
}
