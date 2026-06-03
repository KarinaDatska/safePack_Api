using Microsoft.EntityFrameworkCore;
using pakyvalniMaterialuApi.Data;
using pakyvalniMaterialuApi.DTOs;
using pakyvalniMaterialuApi.Models;

namespace pakyvalniMaterialuApi.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly ICartService _cartService;

    public OrderService(AppDbContext context, ICartService cartService)
    {
        _context = context;
        _cartService = cartService;
    }

    public async Task<OrderDto> CreateFromCartAsync(string userId, CreateOrderDto dto)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("Користувача не знайдено.");

        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null || cart.Items.Count == 0)
        {
            throw new InvalidOperationException("Кошик порожній.");
        }

        var order = new Order
        {
            UserId = userId,
            CustomerName = string.IsNullOrWhiteSpace(dto.CustomerName)
                ? $"{user.FirstName} {user.LastName}".Trim()
                : dto.CustomerName.Trim(),
            Phone = string.IsNullOrWhiteSpace(dto.Phone) ? user.Phone ?? "" : dto.Phone.Trim(),
            DeliveryAddress = string.IsNullOrWhiteSpace(dto.DeliveryAddress) ? null : dto.DeliveryAddress.Trim(),
            Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim(),
            Items = cart.Items.Select(item =>
            {
                var isWholesale = item.Quantity >= item.Product.MinOptQuantity;
                var price = isWholesale ? item.Product.PriceOpt : item.Product.PriceRetail;

                return new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    ImageUrl = item.Product.ImageUrl,
                    Price = price,
                    Quantity = item.Quantity,
                    TotalPrice = price * item.Quantity
                };
            }).ToList()
        };

        order.TotalPrice = order.Items.Sum(item => item.TotalPrice);

        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cart.Items);
        await _context.SaveChangesAsync();

        return await GetOrderDtoAsync(order.Id) ?? throw new InvalidOperationException("Замовлення не збережено.");
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(string userId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => MapOrder(o))
            .ToListAsync();
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync()
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => MapOrder(o))
            .ToListAsync();
    }

    private async Task<OrderDto?> GetOrderDtoAsync(int id)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.Id == id)
            .Select(o => MapOrder(o))
            .FirstOrDefaultAsync();
    }

    private static OrderDto MapOrder(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            Status = order.Status,
            TotalPrice = order.TotalPrice,
            CustomerName = order.CustomerName,
            Phone = order.Phone,
            DeliveryAddress = order.DeliveryAddress,
            Comment = order.Comment,
            CreatedAt = order.CreatedAt,
            Items = order.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                ImageUrl = item.ImageUrl,
                Price = item.Price,
                Quantity = item.Quantity,
                TotalPrice = item.TotalPrice
            }).ToList()
        };
    }
}
