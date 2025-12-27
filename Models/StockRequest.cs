using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public enum StockRequestStatus
    {
        Pending,
        Approved,
        Rejected
    }
    public class StockRequest
    {
        [Key]
        public int Id { get; set; }
        public Guid RequestedById { get; set; }         // FK to Employee
        public DateTime RequestedDate { get; set; } = DateTime.Now;
        public StockRequestStatus Status { get; set; } = StockRequestStatus.Pending;
        public DateTime? ProcessedDate { get; set; } = null!; // When request was processed
        public Guid? ProcessedById { get; set; }

        // Navigation
        public ApplicationUser RequestedBy { get; set; } = null!;
        public ApplicationUser? ProcessedBy { get; set; } // Who processed the request, if any
        public ICollection<StockRequestItem> Items { get; set; } = new List<StockRequestItem>();
    }
}
