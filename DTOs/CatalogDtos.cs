using System.ComponentModel.DataAnnotations;

namespace Mobix.DTOs
{
    public class PhoneBrandDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreatePhoneBrandDto
    {
        [Required(ErrorMessage = "Brand name is required")]
        public string Name { get; set; } = string.Empty;
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Category name is required")]
        public string Name { get; set; } = string.Empty;
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int PhoneBrandId { get; set; }
        public string? PhoneBrandName { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int TotalAvailableStock { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class CreateProductDto
    {
        [Required(ErrorMessage = "Product name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product model is required")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }

        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        [Required]
        public int PhoneBrandId { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
