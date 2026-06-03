using pakyvalniMaterialuApi.DTOs;

namespace pakyvalniMaterialuApi.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProductsAsync(
            string? category,
            string? search,
            decimal? minPrice,  // 🔹 Має бути тут
            decimal? maxPrice,  // 🔹 Має бути тут
            string? sortBy,
            string? sortOrder,
            int page,
            int size);

        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateProductDto dto);
        Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto dto);
        Task<bool> DeleteProductAsync(int id);
    }
}