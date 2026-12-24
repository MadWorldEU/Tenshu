namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// Thrown when a domain rule or invariant is violated.
/// </summary>
public class DomainException : Exception
{
    /// <summary>Creates a domain exception without a message.</summary>
    public DomainException()
    {
    }

    /// <summary>Creates a domain exception with a message that explains which rule was violated.</summary>
    /// <param name="message">The message, safe to show to the user.</param>
    public DomainException(string message) : base(message)
    {
    }

    /// <summary>Creates a domain exception with a message and the exception that caused it.</summary>
    /// <param name="message">The message, safe to show to the user.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public DomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
