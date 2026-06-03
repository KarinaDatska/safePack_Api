namespace pakyvalniMaterialuApi.DTOs
{
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public decimal PriceRetail { get; set; }
        public decimal PriceOpt { get; set; }
        public int Quantity { get; set; }

        // 🔹 Отримуємо ліміт опту з бази
        public int MinOptQuantity { get; set; }
        public string? WholesaleRule { get; set; }

        // 🔹 Супер-логіка під прайс тата: порівнюємо кількість із персональним лімітом товару!
        public bool IsWholesale => Quantity >= MinOptQuantity;
        public decimal EffectivePrice => IsWholesale ? PriceOpt : PriceRetail;

        public decimal TotalPrice => EffectivePrice * Quantity;
    }
}
