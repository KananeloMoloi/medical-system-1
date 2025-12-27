namespace WebApplicationMVC.ViewModels.StockTake
{
    public class StockTakeViewModel
    {
        public int Id { get; set; }
        public string ConsumableName { get; set; }
        public int CountedQuantity { get; set; }
        public int Difference { get; set; }
        public DateTime PerformedAt { get; set; }
    }
}
