namespace Application.Exceptions;

public sealed class DuplicateEmailException : Exception
{
    public DuplicateEmailException(
        string message = "Email already Exists/ Duplicate email address."
    )
        : base(message) { }
}
