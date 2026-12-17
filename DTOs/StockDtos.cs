using System.ComponentModel.DataAnnotations;

namespace Mobix.DTOs
{
    public class StockDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductModel { get; set; }
        public int BranchId { get; set; }
        public string? BranchName { get; set; }
        public int Quantity { get; set; }
    }

    public class AddStockDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")]
        public int Quantity { get; set; }
    }

    public class UpdateStockQuantityDto
    {
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")]
        public int Quantity { get; set; }
    }
}
