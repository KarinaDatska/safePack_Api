namespace pakyvalniMaterialuApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal PriceRetail { get; set; }
        public decimal PriceOpt { get; set; }
        public string Category { get; set; } = null!;
        public string Unit { get; set; } = null!;
        public string? ImageUrl { get; set; }

        public int MinOptQuantity { get; set; } = 1;
        public string? WholesaleRule { get; set; }
    }
}
