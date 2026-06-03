using System.ComponentModel.DataAnnotations;

namespace pakyvalniMaterialuApi.DTOs
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Назва товару є обов'язковою.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Назва має бути від 3 до 100 символів.")]
        public string Name { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Опис не може перевищувати 500 символів.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Роздрібна ціна є обов'язальною.")]
        [Range(0.01, 100000, ErrorMessage = "Роздрібна ціна повинна бути більшою за 0.")]
        public decimal PriceRetail { get; set; }

        [Required(ErrorMessage = "Оптова ціна є обов'язальною.")]
        [Range(0.01, 100000, ErrorMessage = "Оптова ціна повинна бути більшою за 0.")]
        public decimal PriceOpt { get; set; }

        [Required(ErrorMessage = "Категорія є обов'язковою.")]
        public string Category { get; set; } = null!;

        [Required(ErrorMessage = "Одиниця виміру (unit) є обов'язковою.")]
        [StringLength(10, ErrorMessage = "Занадто довга одиниця виміру (макс. 10 символів).")]
        public string Unit { get; set; } = null!;

        [Url(ErrorMessage = "Поле зображення має містити коректне URL-посилання.")]
        [RegularExpression(@".*\.(jpg|jpeg|png|webp|gif)$", ErrorMessage = "Посилання має вести на зображення у форматі JPG, JPEG, PNG, WEBP або GIF.")]
        [StringLength(500, ErrorMessage = "Посилання на зображення не може перевищувати 500 символів.")]
        public string? ImageUrl { get; set; }

        [Range(1, 100000, ErrorMessage = "Мінімальна кількість для опту має бути більшою за 0.")]
        public int MinOptQuantity { get; set; } = 1;

        [StringLength(100, ErrorMessage = "Умова опту не може перевищувати 100 символів.")]
        public string? WholesaleRule { get; set; }
    }
}
