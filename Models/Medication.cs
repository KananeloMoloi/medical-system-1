using System.ComponentModel.DataAnnotations;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class Medication
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? DosageForm { get; set; } // e.g., "Tablet", "Syrup", "Injection"
        public int? Strength { get; set; } // e.g., "500mg", "10ml"
        public bool IsDiscontinued { get; set; } = false;

        public ICollection<WardMedication> WardMedications { get; set; } = new List<WardMedication>();

        //Kananelo
        public virtual ICollection<AdministerMedication> AdministerMedications { get; set; } = new List<AdministerMedication>();

    }
}
