using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class PrescriptionItem
    {
        public int Id { get; set; }
        public int PrescriptionId { get; set; } // FK to Prescription
        public int? WardMedicationId { get; set; } // optional
        public WardMedication? WardMedication { get; set; }

        public int? WardConsumableId { get; set; } // optional
        public WardConsumable? WardConsumable { get; set; }
        public string Frequency { get; set; } = string.Empty; // e.g., "Twice a day", "Once a week"
        public string Duration { get; set; } = string.Empty; // e.g., "7 days", "2 weeks"

        // Navigation properties
        public virtual Prescription Prescription { get; set; } = null!; // Navigation to Prescription
        public ICollection<DispenseRecord> DispenseRecords { get; set; } = new List<DispenseRecord>();

        //Kananelo
        public virtual ICollection<MedicineSchedule> MedicineSchedules { get; set; } = new List<MedicineSchedule>();
    }
}
