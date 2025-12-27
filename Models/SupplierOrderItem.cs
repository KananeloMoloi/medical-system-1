using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models
{
    public class SupplierOrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SupplierOrderId { get; set; }
        public SupplierOrder SupplierOrder { get; set; }

        public int? ConsumableId { get; set; }
        public Consumable? Consumable { get; set; }

        public int? MedicationId { get; set; }
        public Medication? Medication { get; set; }

        [Required]
        public int Quantity { get; set; }

        public int? StockAlertId { get; set; }
        public StockAlert? StockAlert { get; set; }

        [NotMapped]
        public string ItemName => Consumable?.Name ?? Medication?.Name ?? "Unknown";

    }
}