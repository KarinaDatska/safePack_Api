using System.ComponentModel.DataAnnotations;

namespace pakyvalniMaterialuApi.Models;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [MaxLength(256)]
    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    [MaxLength(80)]
    public string FirstName { get; set; } = null!;

    [MaxLength(80)]
    public string LastName { get; set; } = null!;

    [MaxLength(30)]
    public string? Phone { get; set; }

    [MaxLength(20)]
    public string Role { get; set; } = UserRoles.Client;

    public string? RefreshTokenHash { get; set; }

    public DateTime? RefreshTokenExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Client = "Client";
}
