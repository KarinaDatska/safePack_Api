namespace pakyvalniMaterialuApi.DTOs;

public class AuthResponseDto
{
    public string AccessToken { get; set; } = null!;
    public UserDto User { get; set; } = null!;
}
