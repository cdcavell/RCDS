using System.Globalization;
using System.Numerics;

namespace RCDS.Core.Rcds004;

/// <summary>
/// Exact rational number with a <see cref="BigInteger"/> numerator and a positive denominator, kept in lowest terms.
/// The RCDS-004 finite checks compare event coordinates with it, so the boundary case of a common null line
/// (<c>t_q − t_p = |x_q − x_p|</c>) is decided exactly, never in floating point.
/// </summary>
public readonly struct ExactRational : IEquatable<ExactRational>, IComparable<ExactRational>
{
    /// <summary>Creates the rational <paramref name="numerator"/>/<paramref name="denominator"/> in lowest terms.</summary>
    /// <param name="numerator">The numerator.</param>
    /// <param name="denominator">The denominator; must be nonzero.</param>
    public ExactRational(BigInteger numerator, BigInteger denominator)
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

    // default(ExactRational) stores a zero denominator; read it as 1 so that the default value is zero.
    private BigInteger StoredDenominator { get; }

    /// <summary>The value 0.</summary>
    public static ExactRational Zero => new(BigInteger.Zero, BigInteger.One);

    /// <summary>The absolute value.</summary>
    public ExactRational Abs => Numerator.Sign < 0 ? new(-Numerator, Denominator) : this;

    /// <summary>Creates an integer-valued rational.</summary>
    /// <param name="value">The integer.</param>
    /// <returns>The rational <paramref name="value"/>/1.</returns>
    public static ExactRational FromInteger(BigInteger value)
    {
        return new(value, BigInteger.One);
    }

    public static implicit operator ExactRational(int value)
    {
        return FromInteger(value);
    }

    public static ExactRational operator +(ExactRational left, ExactRational right)
    {
        return new((left.Numerator * right.Denominator) + (right.Numerator * left.Denominator), left.Denominator * right.Denominator);
    }

    public static ExactRational operator -(ExactRational left, ExactRational right)
    {
        return new((left.Numerator * right.Denominator) - (right.Numerator * left.Denominator), left.Denominator * right.Denominator);
    }

    public static ExactRational operator *(ExactRational left, ExactRational right)
    {
        return new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);
    }

    public static bool operator ==(ExactRational left, ExactRational right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(ExactRational left, ExactRational right)
    {
        return !left.Equals(right);
    }

    public static bool operator <(ExactRational left, ExactRational right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(ExactRational left, ExactRational right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(ExactRational left, ExactRational right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(ExactRational left, ExactRational right)
    {
        return left.CompareTo(right) >= 0;
    }

    /// <inheritdoc />
    public int CompareTo(ExactRational other)
    {
        return (Numerator * other.Denominator).CompareTo(other.Numerator * Denominator);
    }

    /// <inheritdoc />
    public bool Equals(ExactRational other)
    {
        return Numerator == other.Numerator && Denominator == other.Denominator;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is ExactRational other && Equals(other);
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
