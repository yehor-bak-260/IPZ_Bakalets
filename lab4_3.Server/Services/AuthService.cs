using System.Security.Cryptography;
using System.Text.RegularExpressions;
using lab4_3.Server.Data;
using lab4_3.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_3.Server.Services;

public sealed partial class AuthService
{
    private readonly AppDbContext _db;

    [GeneratedRegex(@"^[A-Za-z0-9_.-]{3,32}$")]
    private static partial Regex LoginRegex();

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServerResponse> RegisterAsync(string? login, string? fullName, string? password)
    {
        var normalizedLogin = (login ?? string.Empty).Trim();
        var normalizedFullName = (fullName ?? string.Empty).Trim();
        var pwd = password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedFullName))
            return ServerResponse.Fail("VALIDATION", "Вкажіть ПІБ пасажира.");

        if (!LoginRegex().IsMatch(normalizedLogin))
            return ServerResponse.Fail("VALIDATION", "Логін має містити від 3 до 32 символів (латиниця, цифри, '_', '-', '.').");

        if (pwd.Length < 8)
            return ServerResponse.Fail("VALIDATION", "Пароль має бути не коротшим за 8 символів.");

        if (!pwd.Any(char.IsUpper) || !pwd.Any(char.IsLower) || !pwd.Any(char.IsDigit) || pwd.All(char.IsLetterOrDigit))
            return ServerResponse.Fail("VALIDATION", "Пароль має містити велику і малу літери, цифру та спецсимвол.");

        var lowerLogin = normalizedLogin.ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Login.ToLower() == lowerLogin))
            return ServerResponse.Fail("USER_EXISTS", "Користувач із таким логіном уже існує.");

        var user = new User
        {
            Login = normalizedLogin,
            FullName = normalizedFullName,
            PasswordHash = DbSeeder.HashPassword(pwd),
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ServerResponse.Fail("USER_EXISTS", "Користувач із таким логіном уже існує.");
        }

        return ServerResponse.Ok(new { userId = user.Id, login = user.Login }, "Реєстрація успішна. Тепер увійдіть у систему.");
    }

    public async Task<ServerResponse> LoginAsync(string? login, string? password)
    {
        var normalizedLogin = (login ?? string.Empty).Trim();
        var pwd = password ?? string.Empty;

        if (string.IsNullOrEmpty(normalizedLogin) || string.IsNullOrEmpty(pwd))
            return ServerResponse.Fail("VALIDATION", "Введіть логін та пароль.");

        var lowerLogin = normalizedLogin.ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Login.ToLower() == lowerLogin);

        if (user is null)
            return ServerResponse.Fail("USER_NOT_FOUND", "Користувача з таким логіном не знайдено.");

        if (!DbSeeder.VerifyPassword(pwd, user.PasswordHash))
            return ServerResponse.Fail("WRONG_PASSWORD", "Невірний пароль.");

        var now = DateTime.UtcNow;
        var expiresAt = now.AddHours(8);
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace('+', '-')
            .Replace('/', '_');

        _db.Sessions.Add(new Session
        {
            UserId = user.Id,
            Token = token,
            CreatedAt = now,
            ExpiresAt = expiresAt
        });

        await _db.SaveChangesAsync();

        var dto = new LoginResultDto(
            user.Id,
            user.Login,
            user.FullName,
            token,
            expiresAt.ToLocalTime().ToString("yyyy-MM-ddTHH:mm:ss")
        );

        return ServerResponse.Ok(dto, "Вхід виконано успішно.");
    }

    public async Task<(bool Ok, Session? Session, ServerResponse? Error)> RequireSessionAsync(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return (false, null, ServerResponse.Fail("UNAUTHORIZED", "Сесія не активна або завершилась. Увійдіть у систему знову."));

        var now = DateTime.UtcNow;
        var session = await _db.Sessions
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Token == token && s.ClosedAt == null && s.ExpiresAt > now);

        if (session is null)
            return (false, null, ServerResponse.Fail("UNAUTHORIZED", "Сесія не активна або завершилась. Увійдіть у систему знову."));

        return (true, session, null);
    }

    public async Task<ServerResponse> LogoutAsync(string? token)
    {
        var (ok, session, error) = await RequireSessionAsync(token);
        if (!ok || session is null)
            return error!;

        session.ClosedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ServerResponse.Ok(null, "Ви успішно вийшли з системи.");
    }
}