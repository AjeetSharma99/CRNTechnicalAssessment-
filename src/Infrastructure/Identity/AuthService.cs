using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity;

public class AuthService(AppDbContext db, JwtService jwt)
{
    public async Task<(string access, string refresh, int id, string role)?> Login(
        string username,
        string password,
        CancellationToken ct)
    {
        var u = await db.AppUsers
            .SingleOrDefaultAsync(x => x.UserName == username, ct);

        if (u is null || !BCrypt.Net.BCrypt.Verify(password, u.PasswordHash))
            return null;

        var refresh = jwt.CreateRefreshToken();

        db.RefreshTokens.Add(
            new RefreshToken
            {
                AppUserId = u.Id,
                Token = refresh,
                ExpiresOn = DateTime.UtcNow.AddDays(7)
            });

        await db.SaveChangesAsync(ct);

        return (
            jwt.CreateAccessToken(u.Id, u.UserName, u.Role),
            refresh,
            u.Id,
            u.Role
        );
    }
}