using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels.StockAlert
{
    public class StockAlertViewModel
    {
        public int Id { get; set; }
        public int? MedicationId { get; set; }
        public Models.WardMedication? Medication { get; set; }
        //public string MedicationName { get; set; }
        public int? ConsumableId { get; set; }
        public Models.WardConsumable? Consumable { get; set; }
        //public string ConsumableName { get; set; }
        public int CurrentQuantity { get; set; }
        public int ReorderLevel { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsResolved { get; set; } = false;
    }
}
