using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class InventoryItem
    {
        [Key]
        public int Id { get; set; }

       
        public int? ConsumableId { get; set; }
        public Consumable? Consumable { get; set; }

        public int? MedicationId { get; set; }
        public Medication? Medication { get; set; }

        public int Quantity { get; set; }
        public int ReorderLevel { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.Now;   
    }
}
