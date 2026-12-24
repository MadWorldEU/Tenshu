namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// Thrown when a domain rule or invariant is violated.
/// </summary>
public class DomainException : Exception
{
    public DomainException()
    {
    }

    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
