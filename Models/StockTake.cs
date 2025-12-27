using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class StockTake
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int InventoryItemId { get; set; }
        public InventoryItem InventoryItem { get; set; }

        public int? WardConsumableId { get; set; }
        public WardConsumable? WardConsumable { get; set; }

        public int? WardMedicationId { get; set; }
        public WardMedication? WardMedication { get; set; }

        public int QuantityCounted { get; set; }
        
        public DateTime LastUpdate { get; set; } = DateTime.Now;

        public string? Notes { get; set; } = string.Empty;

        public Guid PerformedById { get; set; } // FK to Employee who performed the transaction
        public ApplicationUser PerformedBy { get; set; } = null!; // Navigation to Employee who performed the transaction
        public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
    }
}
