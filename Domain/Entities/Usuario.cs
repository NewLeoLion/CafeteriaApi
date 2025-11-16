namespace CafeteriaApi.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int? ClienteId { get; set; }

    public virtual Cliente? Cliente { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Role { get; set; } = "User"; // Role for authorization (e.g. Admin, User)
}
