namespace Application.Exceptions;

/// <summary>
/// Used when login or refresh-token credentials cannot be accepted.
/// The API layer maps this exception to HTTP 401 Unauthorized.
/// </summary>
public sealed class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException(string message = "Invalid credentials.")
        : base(message) { }
}
