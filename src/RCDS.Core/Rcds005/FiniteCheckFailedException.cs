namespace RCDS.Core.Rcds005;

/// <summary>Thrown when an RCDS-005 finite check fails or an expected witness is missing.</summary>
public sealed class FiniteCheckFailedException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="FiniteCheckFailedException"/> class.</summary>
    public FiniteCheckFailedException()
    {
    }

    /// <summary>Initializes a new instance with a message naming the failed check.</summary>
    public FiniteCheckFailedException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance with a message and the exception that caused it.</summary>
    public FiniteCheckFailedException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
