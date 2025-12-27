using System.ComponentModel.DataAnnotations;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels.WardtockTake
{
    public class WardtockTakeViewModel
    {
        [Required(ErrorMessage = "Ward selection is required")]
        public int WardId { get; set; }

        [Required(ErrorMessage = "Stock take date is required")]
        public DateTime StockTakeDate { get; set; } = DateTime.Now;

        public List<WardtockTakeItem>? Items { get; set; }
    }

    public class WardtockTakeItem
    {
        [Required(ErrorMessage = "Ward consumable selection is required")]
        public int WardConsumableId { get; set; }

        [Required(ErrorMessage = "System quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "System quantity must be non-negative")]
        public int SystemQuantity { get; set; }

        [Required(ErrorMessage = "Counted quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Counted quantity must be non-negative")]
        public int CountedQuantity { get; set; }

        public string? Remarks { get; set; }
    }

}
