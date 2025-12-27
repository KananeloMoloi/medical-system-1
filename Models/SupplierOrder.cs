

using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class SupplierOrder
    {
        [Key]
        public int Id { get; set; }
        public int InventoryId { get; set; }
        public SupplierOrderStatus Status { get; set; } = SupplierOrderStatus.Pending;

        public DateTime OrderAt { get; set; } = DateTime.Now;
        public DateTime ProcessedAt { get; set; }
        public DateTime RecievedAt { get; set; }

        // Navigation
        public ICollection<SupplierOrderItem> Items { get; set; } = new List<SupplierOrderItem>();
    }

    public enum SupplierOrderStatus
    {
        Pending,
        Processed,
        Shipped,
        Delivered,
        Cancelled
    }
}
