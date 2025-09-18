namespace Auth.Domain.Exceptions;

public class EmailAlreadyExistsException : AuthExceptions
{
    public EmailAlreadyExistsException() : base("Email already exists.") { }
}