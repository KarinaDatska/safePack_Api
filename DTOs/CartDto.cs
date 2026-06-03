namespace pakyvalniMaterialuApi.DTOs
{
    public class CartDto
    {
        public string UserId { get; set; } = null!;
        public List<CartItemDto> Items { get; set; } = new();

        // Автоматичний підрахунок суми всього кошика
        public decimal TotalCartPrice => Items.Sum(item => item.TotalPrice);
    }
}