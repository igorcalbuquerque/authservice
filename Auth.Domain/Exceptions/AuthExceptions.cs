namespace Auth.Domain.Exceptions;

public class AuthExceptions : Exception
{
    public AuthExceptions(string message) : base(message) { }
}