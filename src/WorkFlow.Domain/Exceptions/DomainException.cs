namespace WorkFlow.Domain.Exceptions;

/// <summary>
/// Thrown when a domain rule is violated.
/// These exceptions bubble up as 422 Unprocessable Entity.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }

    public DomainException(string message, Exception innerException)
        : base(message, innerException) { }
}
