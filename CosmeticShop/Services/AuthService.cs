using System.Security.Cryptography;
using System.Text;
using CosmeticShop.Data;
using CosmeticShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CosmeticShop.Services;

public class AuthService
{
    private readonly ShopDbContext _db;

    public AuthService(ShopDbContext db) => _db = db;

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public async Task<User?> LoginAsync(string login, string password)
    {
        var hash = HashPassword(password);
        return await _db.Users
            .FirstOrDefaultAsync(u => u.Login == login && u.PasswordHash == hash);
    }

    public async Task<User> RegisterAsync(string login, string password, string fullName)
    {
        if (await _db.Users.AnyAsync(u => u.Login == login))
        {
            throw new InvalidOperationException("Пользователь с таким логином уже существует");
        }

        var user = new User
        {
            Login = login.Trim(),
            PasswordHash = HashPassword(password),
            FullName = fullName.Trim(),
            Role = UserRole.Client
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
}
