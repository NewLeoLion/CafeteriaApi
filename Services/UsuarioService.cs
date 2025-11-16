using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Infra.Data;
using CafeteriaApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace CafeteriaApi.Services;

public class UsuarioService : IUsuarioService
{
    private readonly CafeteriaDbContext _db;

    public UsuarioService(CafeteriaDbContext db)
    {
        _db = db;
    }

    public async Task<Usuario> CreateAsync(string email, string password, int? clienteId = null, string role = "User")
    {
        if (await _db.Usuarios.AnyAsync(u => u.Email == email))
            throw new InvalidOperationException("Usuário já existe");

        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = HashPassword(password, salt);
        var passwordHash = Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);

        var user = new Usuario
        {
            Email = email,
            PasswordHash = passwordHash,
            ClienteId = clienteId,
            Role = role
        };

        _db.Usuarios.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> ValidateCredentialsAsync(string email, string password)
    {
        var user = await GetByEmailAsync(email);
        if (user is null) return false;

        var parts = user.PasswordHash.Split('.');
        if (parts.Length != 2) return false;

        var salt = Convert.FromBase64String(parts[0]);
        var storedHash = Convert.FromBase64String(parts[1]);

        var hash = HashPassword(password, salt);

        return CryptographicOperations.FixedTimeEquals(storedHash, hash);
    }

    private static byte[] HashPassword(string password, byte[] salt)
    {
        using var derive = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        return derive.GetBytes(32);
    }

    // New helper to set role
    public async Task AssignRoleAsync(int userId, string role)
    {
        var user = await _db.Usuarios.FindAsync(userId);
        if (user is null) throw new InvalidOperationException("Usuário não encontrado");
        user.Role = role;
        _db.Usuarios.Update(user);
        await _db.SaveChangesAsync();
    }
}
