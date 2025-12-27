namespace WebApplicationMVC.Models
{
    public class WardInventoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!; // Medication / Consumable
        public int Quantity { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsLowStock { get; set; }
        public int WardId { get; set; }
        public string WardName { get; set; } = null!;

    }
}
