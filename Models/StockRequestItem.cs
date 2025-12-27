using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class StockRequestItem
    {
        [Key]
        public int Id { get; set; }

        public int StockRequestId { get; set; }
        public StockRequest StockRequest { get; set; } = null!;

        public int? WardConsumableId { get; set; }
        public WardConsumable? WardConsumable { get; set; } = null!;

        public int? WardMedicationId { get; set; }
        public WardMedication? WardMedication { get; set; } = null!;


        public int RequestedQuantity { get; set; } = 0;
        public int ApprovedQuantity { get; set; } = 0;
        public StockRequestStatus Status { get; set; } = StockRequestStatus.Pending;
        public string? Reason { get; set; }
    }
}
