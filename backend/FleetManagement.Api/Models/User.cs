using System.ComponentModel.DataAnnotations;

namespace FleetManagement.Api.Models;

/// <summary>Application user able to sign in and manage the fleet.</summary>
public class User
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    /// <summary>BCrypt hash of the user's password. Plaintext is never stored.</summary>
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
