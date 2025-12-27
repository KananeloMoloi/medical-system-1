using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.ViewModels
{
    public class InventoryViewModel
    {
        public int Id { get; set; }
        public string DisplayId => $"INV{Id:D3}"; // e.g. 1 → INV001, 45 → INV045
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int ReorderLevel { get; set; }
        public DateTime AddedOn { get; set; }
    }

    public class InventoryCreateViewModel
    {
        [Required]
        public string ItemType { get; set; } = string.Empty; // "Consumable" or "Medication"

        // Common fields
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int ReorderLevel { get; set; }

        // Consumable-specific
        public string? UnitOfMeasure { get; set; }

        // Medication-specific
        public string? DosageForm { get; set; }
        public int? Strength { get; set; }
    }

}
