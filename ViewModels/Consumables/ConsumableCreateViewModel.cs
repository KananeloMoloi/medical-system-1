namespace WebApplicationMVC.ViewModels.Consumables
{
    public class ConsumableCreateViewModel
    {
        public string Name { get; set; } = string.Empty;      // e.g. "Gloves", "IV Bag"
        public string Description { get; set; } = string.Empty;  // e.g. "Sterile latex gloves", "500ml IV saline bag"
        public string UnitOfMeasure { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
