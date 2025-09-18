namespace Auth.Domain.Exceptions;

public class InvalidCredentialsException : AuthExceptions
{
    public InvalidCredentialsException() : base("Invalid credentials.") { }
}