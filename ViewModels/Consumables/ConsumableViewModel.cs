namespace WebApplicationMVC.ViewModels.Consumables
{
    public class ConsumableViewModel
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public string? UnitOfMeasure { get; set; }
        public bool IsActive { get; init; }
        public DateTime? CreatedOn { get; init; }
    }

    public class ConsumableListViewModel
    {
        public List<ConsumableViewModel> Items { get; set; }
    }
}
