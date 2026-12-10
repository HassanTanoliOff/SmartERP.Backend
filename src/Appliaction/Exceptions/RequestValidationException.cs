namespace Application.Exceptions;

/// <summary>
/// Represents a request that fails application validation.
/// The API layer converts this exception into an RFC 7807 ProblemDetails response.
/// </summary>
public sealed class RequestValidationException : Exception
{
    // Keeping errors grouped by property lets the API return useful field-level messages.
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public RequestValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
}
