using CafeteriaApi.Domain.Entities;

namespace CafeteriaApi.Interfaces;

public interface IUsuarioService
{
    Task<Usuario> CreateAsync(string email, string password, int? clienteId = null, string role = "User");
    Task<Usuario?> GetByEmailAsync(string email);
    Task<bool> ValidateCredentialsAsync(string email, string password);
    Task AssignRoleAsync(int userId, string role);
}
