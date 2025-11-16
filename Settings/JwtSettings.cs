using System.ComponentModel.DataAnnotations;

namespace CafeteriaApi.Settings;

public class JwtSettings
{
    [Required]
    public string Key { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Required]
    [Range(1, 525600)] // up to 1 year in minutes
    public int ExpiryMinutes { get; set; }
}
