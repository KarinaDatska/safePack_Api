using pakyvalniMaterialuApi.DTOs;

namespace pakyvalniMaterialuApi.Services;

public interface IAuthService
{
    Task<(AuthResponseDto Response, string RefreshToken)> RegisterAsync(RegisterRequestDto dto);
    Task<(AuthResponseDto Response, string RefreshToken)> LoginAsync(LoginRequestDto dto, bool adminOnly = false);
    Task<(string AccessToken, string RefreshToken)> RefreshAsync(string refreshToken);
    Task<UserDto?> GetUserAsync(string userId);
    Task LogoutAsync(string userId);
}
