using System.ComponentModel.DataAnnotations;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
    public class StockRequestViewModel
    {
        public int AlertId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int CurrentQuantity { get; set; }
        public int ReorderLevel { get; set; }

        [Required]
        [Range(1, 10000, ErrorMessage = "Enter a valid quantity.")]
        public int RequestedQuantity { get; set; }

        [StringLength(200)]
        public string? Reason { get; set; }

        public List<StockRequestItem> Items { get; set; } = new List<StockRequestItem>();
    }
}
