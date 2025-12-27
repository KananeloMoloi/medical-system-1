
using System.ComponentModel.DataAnnotations;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class Ward
    {
        [Key]
        public int WardId { get; set; }
        [Required, StringLength(100)]
        public string? Name { get; set; }

        [Range(1, 1000)]
        public int TotalBeds { get; set; }

        [Range(0, 1000)]
        [Display(Name = "Available Beds")]
        public int AvailableBeds { get; set; }

        public ICollection<Bed>? Beds { get; set; }

        public ICollection<Patient> Patients { get; set; } = new List<Patient>();
        
        public ICollection<PatientVisit> PatientVisits { get; set; } = new List<PatientVisit>();
        public ICollection<WardConsumable> Consumables { get; set; } = new List<WardConsumable>();
        public ICollection<WardMedication> Medications { get; set; } = new List<WardMedication>();


        //Kananelo
        public virtual ICollection<MedicationTime> MedicationTimes { get; set; } = new List<MedicationTime>();
        public virtual ICollection<DoctorNotifications> DoctorNotifications { get; set; } = new List<DoctorNotifications>();

    }
}
