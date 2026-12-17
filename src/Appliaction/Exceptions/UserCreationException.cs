namespace Application.Exceptions;

public sealed class UserCreationException : Exception
{
    public UserCreationException(string message = "Failed to create user.")
        : base(message) { }
}
