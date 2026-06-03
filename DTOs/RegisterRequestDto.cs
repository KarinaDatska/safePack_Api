using System.ComponentModel.DataAnnotations;

namespace pakyvalniMaterialuApi.DTOs;

public class RegisterRequestDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = null!;

    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string FirstName { get; set; } = null!;

    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string LastName { get; set; } = null!;

    [StringLength(30)]
    public string? Phone { get; set; }
}
