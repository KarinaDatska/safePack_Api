namespace pakyvalniMaterialuApi.DTOs;

public class OrderDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public string Status { get; set; } = null!;
    public decimal TotalPrice { get; set; }
    public string CustomerName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? DeliveryAddress { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}
