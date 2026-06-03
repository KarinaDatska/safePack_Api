using pakyvalniMaterialuApi.DTOs;

namespace pakyvalniMaterialuApi.Services
{
    public interface ICartService
    {
        Task<CartDto> GetCartAsync(string userId);
        Task<CartDto> AddToCartAsync(AddToCartDto dto);
        Task<CartDto> UpdateQuantityAsync(string userId, int productId, int quantity);
        Task<CartDto> RemoveFromCartAsync(string userId, int productId);
        Task ClearCartAsync(string userId);
    }
}