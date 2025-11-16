using System.ComponentModel.DataAnnotations;

namespace CafeteriaApi.Settings;

public class DatabaseSettings
{
    [Required]
    public string DefaultConnection { get; set; } = string.Empty;
}
