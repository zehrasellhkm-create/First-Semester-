using LabAccess.Api.Data;
using LabAccess.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LabAccess.Api.Services;

// Проверка логина и пароля. Пароль сравнивается с hash через PasswordHasher (ASP.NET Identity):
// свой «хэш» не пишем, Base64 и открытый текст не храним.
public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public AuthService(AppDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<User?> CheckPasswordAsync(string login, string password)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Login == login);
        if (user == null)
            return null;

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}
