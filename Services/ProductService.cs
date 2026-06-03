using Microsoft.EntityFrameworkCore;
using pakyvalniMaterialuApi.Data;
using pakyvalniMaterialuApi.DTOs;
using pakyvalniMaterialuApi.Models;

namespace pakyvalniMaterialuApi.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsAsync(
            string? category,
            string? search,
            decimal? minPrice,  // 🔹 Додано
            decimal? maxPrice,  // 🔹 Додано
            string? sortBy,
            string? sortOrder,
            int page,
            int size)
        {
            if (page < 1) page = 1;
            if (size < 1) size = 10;

            var query = _context.Products.AsQueryable();

            // Фільтрація за категорією
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => p.Category.ToLower() == category.ToLower());
            }

            // Пошук за назвою
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));
            }

            // 🔹 Фільтрація за ціною (роздрібною)
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.PriceRetail >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.PriceRetail <= maxPrice.Value);
            }

            // Сортування
            bool isDesc = sortOrder?.ToLower() == "desc";
            query = sortBy?.ToLower() switch
            {
                "name" => isDesc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "priceretail" => isDesc ? query.OrderByDescending(p => p.PriceRetail) : query.OrderBy(p => p.PriceRetail),
                "priceopt" => isDesc ? query.OrderByDescending(p => p.PriceOpt) : query.OrderBy(p => p.PriceOpt),
                "category" => isDesc ? query.OrderByDescending(p => p.Category) : query.OrderBy(p => p.Category),
                _ => isDesc ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id)
            };

            // Пагінація та мапінг
            return await query
                .Skip((page - 1) * size)
                .Take(size)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    PriceRetail = p.PriceRetail,
                    PriceOpt = p.PriceOpt,
                    Category = p.Category,
                    Unit = p.Unit,
                    ImageUrl = p.ImageUrl,
                    MinOptQuantity = p.MinOptQuantity,
                    WholesaleRule = p.WholesaleRule
                })
                .ToListAsync();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                PriceRetail = product.PriceRetail,
                PriceOpt = product.PriceOpt,
                Category = product.Category,
                Unit = product.Unit,
                ImageUrl = product.ImageUrl,
                MinOptQuantity = product.MinOptQuantity,
                WholesaleRule = product.WholesaleRule
            };
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                PriceRetail = dto.PriceRetail,
                PriceOpt = dto.PriceOpt,
                Category = dto.Category,
                Unit = dto.Unit,
                ImageUrl = dto.ImageUrl,
                MinOptQuantity = dto.MinOptQuantity,
                WholesaleRule = dto.WholesaleRule
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                PriceRetail = product.PriceRetail,
                PriceOpt = product.PriceOpt,
                Category = product.Category,
                Unit = product.Unit,
                ImageUrl = product.ImageUrl,
                MinOptQuantity = product.MinOptQuantity,
                WholesaleRule = product.WholesaleRule
            };
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.PriceRetail = dto.PriceRetail;
            product.PriceOpt = dto.PriceOpt;
            product.Category = dto.Category;
            product.Unit = dto.Unit;
            product.ImageUrl = dto.ImageUrl;
            product.MinOptQuantity = dto.MinOptQuantity;
            product.WholesaleRule = dto.WholesaleRule;

            await _context.SaveChangesAsync();

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                PriceRetail = product.PriceRetail,
                PriceOpt = product.PriceOpt,
                Category = product.Category,
                Unit = product.Unit,
                ImageUrl = product.ImageUrl,
                MinOptQuantity = product.MinOptQuantity,
                WholesaleRule = product.WholesaleRule
            };
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
