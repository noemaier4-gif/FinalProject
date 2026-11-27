using Microsoft.EntityFrameworkCore;
using VisionLearn.Server.Data;
using VisionLearn.Server.DTOs;
using VisionLearn.Server.Models;

namespace VisionLearn.Server.Services;

public enum AuthStatus
{
    Success,
    UsernameTaken,
    InvalidCredentials
}

public record AuthResult(AuthStatus Status, AuthResponseDto? Response = null);

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterRequestDto request);
    Task<AuthResult> LoginAsync(LoginRequestDto request);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;

    public AuthService(AppDbContext db, IPasswordHasher hasher, ITokenService tokens)
    {
        _db = db;
        _hasher = hasher;
        _tokens = tokens;
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequestDto request)
    {
        string username = Normalize(request.Username);

        if (await _db.Users.AnyAsync(u => u.Username == username))
        {
            return new AuthResult(AuthStatus.UsernameTaken);
        }

        var (hash, salt) = _hasher.Hash(request.Password);
        var user = new User
        {
            Username = username,
            PasswordHash = hash,
            PasswordSalt = salt
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return new AuthResult(AuthStatus.Success, BuildResponse(user));
    }

    public async Task<AuthResult> LoginAsync(LoginRequestDto request)
    {
        string username = Normalize(request.Username);
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Username == username);

        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            return new AuthResult(AuthStatus.InvalidCredentials);
        }

        return new AuthResult(AuthStatus.Success, BuildResponse(user));
    }

    private AuthResponseDto BuildResponse(User user)
    {
        var (token, expiresAt) = _tokens.CreateToken(user);
        return new AuthResponseDto(user.Id, user.Username, token, expiresAt);
    }

    private static string Normalize(string username) => username.Trim().ToLowerInvariant();
}
