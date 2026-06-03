using System.ComponentModel.DataAnnotations;

namespace pakyvalniMaterialuApi.DTOs
{
    public class AddToCartDto
    {
        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public int ProductId { get; set; }

        [Range(1, 1000, ErrorMessage = "Кількість має бути від 1 до 1000")]
        public int Quantity { get; set; } = 1;
    }
}