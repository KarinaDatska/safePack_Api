using Microsoft.EntityFrameworkCore;
using pakyvalniMaterialuApi.Data;
using pakyvalniMaterialuApi.DTOs;
using pakyvalniMaterialuApi.Models;

namespace pakyvalniMaterialuApi.Services
{
    public class CartService : ICartService
    {
        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }

        // Допоміжний метод для пошуку або створення кошика в БД
        private async Task<Cart> GetOrCreateCartInternalAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        // Мапінг на красивий DTO
        private CartDto MapToDto(Cart cart)
        {
            return new CartDto
            {
                UserId = cart.UserId,
                Items = cart.Items.Select(i => new CartItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    ImageUrl = i.Product.ImageUrl,
                    PriceRetail = i.Product.PriceRetail,
                    PriceOpt = i.Product.PriceOpt,
                    Quantity = i.Quantity,
                    // 🔹 Передаємо ліміт опту конкретного товару в DTO кошика!
                    MinOptQuantity = i.Product.MinOptQuantity,
                    WholesaleRule = i.Product.WholesaleRule
                }).ToList()
            };
        }

        public async Task<CartDto> GetCartAsync(string userId)
        {
            var cart = await GetOrCreateCartInternalAsync(userId);
            return MapToDto(cart);
        }

        public async Task<CartDto> AddToCartAsync(AddToCartDto dto)
        {
            var cart = await GetOrCreateCartInternalAsync(dto.UserId);
            var productExists = await _context.Products.AnyAsync(p => p.Id == dto.ProductId);

            if (!productExists)
            {
                throw new KeyNotFoundException("Товар не знайдено.");
            }

            // Перевіряємо, чи є вже такий товар в кошику
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity; // Додаємо кількість
            }
            else
            {
                // Додаємо новий елемент
                var newItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };
                _context.CartItems.Add(newItem);
            }

            await _context.SaveChangesAsync();

            // Перезавантажуємо дані з продуктами для мапінгу
            return await GetCartAsync(dto.UserId);
        }

        public async Task<CartDto> UpdateQuantityAsync(string userId, int productId, int quantity)
        {
            if (quantity > 100000)
            {
                throw new ArgumentException("Кількість товару занадто велика.");
            }

            var cart = await GetOrCreateCartInternalAsync(userId);
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    _context.CartItems.Remove(item); // Якщо скрутили в 0 — видаляємо з кошика
                }
                else
                {
                    item.Quantity = quantity;
                }
                await _context.SaveChangesAsync();
            }

            return await GetCartAsync(userId);
        }

        public async Task<CartDto> RemoveFromCartAsync(string userId, int productId)
        {
            var cart = await GetOrCreateCartInternalAsync(userId);
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return await GetCartAsync(userId);
        }

        public async Task ClearCartAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null && cart.Items.Any())
            {
                _context.CartItems.RemoveRange(cart.Items);
                await _context.SaveChangesAsync();
            }
        }
    }
}
