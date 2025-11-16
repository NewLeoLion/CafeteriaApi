namespace CafeteriaApi.Interfaces;

public interface IAuthService
{
    string GenerateToken(int userId, string email, string role);
}
