namespace MentalHealth.Application.Common.Exceptions;

public sealed class RequestValidationException : Exception
{
    public RequestValidationException(IReadOnlyCollection<string> failures) : base("One or more validation failures occurred.") =>
        Failures = failures;

    public IReadOnlyCollection<string> Failures { get; }
}
