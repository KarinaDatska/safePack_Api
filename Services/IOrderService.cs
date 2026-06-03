using pakyvalniMaterialuApi.DTOs;

namespace pakyvalniMaterialuApi.Services;

public interface IOrderService
{
    Task<OrderDto> CreateFromCartAsync(string userId, CreateOrderDto dto);
    Task<List<OrderDto>> GetUserOrdersAsync(string userId);
    Task<List<OrderDto>> GetAllOrdersAsync();
}
