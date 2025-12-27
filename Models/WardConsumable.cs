using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models
{
    public class WardConsumable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int Quantity { get; set; } = 0;
        public int ReorderLevel { get; set; }

        [Required]
        public int ConsumableId { get; set; }
        public Consumable Consumable { get; set; } = null!;

        [Required]
        public int WardId { get; set; }
        public Ward Ward { get; set; } = null!;
        public DateTime LastUpdated { get; set; } = DateTime.Now;


        public ICollection<StockAlert> StockAlerts { get; set; } = new List<StockAlert>();
        public ICollection<StockTake> StockTake { get; set; } = new List<StockTake>();
        public ICollection<StockRequestItem> StockRequestItems { get; set; } = new List<StockRequestItem>();
        public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();
    }
}
