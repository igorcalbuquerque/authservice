using System.Security.Authentication;
using Auth.Domain.Entities;
using Auth.Domain.Exceptions;
using Auth.Domain.Interfaces;
using Auth.Domain.Interfaces.Services;

namespace Auth.Domain.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<User> RegisterAsync(string email, string password)
    {
        var existingUser = await _userRepository.GetByEmailAsync(email);
        if (existingUser != null)
            throw new EmailAlreadyExistsException();

        var (hash, salt) = _passwordHasher.HashPassword(password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = hash,
            Salt = salt,
            CreatedAt = DateTime.UtcNow,
        };

        await _userRepository.AddAsync(user);
        return user;
    }

    public async Task<string> LoginAsync(string email, string password)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
            throw new InvalidCredentialException();

        if (!_passwordHasher.VerifyPassword(password, user.PasswordHash, user.Salt))
            throw new InvalidCredentialException();

        user.LastLogin = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        return _tokenService.GenerateToken(user);
    }
}