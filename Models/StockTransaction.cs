using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public enum StockTransactionType
    {
        Adjustment,
        Dispense,
        Restock
    }

    public class StockTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        public int StockItemId { get; set; } // FK to StockItem
        public StockTake StockItem { get; set; } = null!; // Navigation to StockItem

        public int Quantity { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public StockTransactionType TransactionType { get; set; } = StockTransactionType.Adjustment;
                
    }
}
