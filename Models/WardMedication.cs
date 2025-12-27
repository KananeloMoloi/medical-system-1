using System.ComponentModel.DataAnnotations;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class WardMedication
    {
        [Key]
        public int Id { get; set; }
        public int WardId { get; set; }
        public Ward Ward { get; set; } = null!;
        public int MedicationId { get; set; }
        public Medication Medication { get; set; } = null!;
        public int Quantity { get; set; } = 0;
        public int Threshold { get; set; }
        public ICollection<StockAlert> StockAlerts { get; set; } = new List<StockAlert>();
        public ICollection<StockTake> StockTakes { get; set; } = new List<StockTake>();
        public ICollection<StockRequest> StockRequests { get; set; } = new List<StockRequest>();
        public ICollection<StockRequestItem> StockRequestItems { get; set; } = new List<StockRequestItem>();
        public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();


        ////Kananelo
        //public virtual ICollection<AdministerMedication> AdministerMedications { get; set; } = new List<AdministerMedication>();
    }
}
