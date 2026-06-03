using System.ComponentModel.DataAnnotations;

namespace pakyvalniMaterialuApi.DTOs;

public class CreateOrderDto
{
    public string? UserId { get; set; }

    [StringLength(160)]
    public string? CustomerName { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(300)]
    public string? DeliveryAddress { get; set; }

    [StringLength(500)]
    public string? Comment { get; set; }
}
