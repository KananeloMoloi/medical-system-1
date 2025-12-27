using Microsoft.AspNetCore.Identity;
using WebApplicationMVC.Controllers.Kananelo;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        // Extended property
        public string? Description { get; set; }
        public bool IsActive { get; set; }


        //Audit Columns
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }

        ////Kananelo Test Roles
        //public virtual ICollection<MedicineSchedule> MedicineSchedules { get; set; } = new List<MedicineSchedule>();
        //public virtual ICollection<AdministerMedication> AdministerMedications { get; set; } = new List<AdministerMedication>();
        //public virtual ICollection<MedicationTime> MedicationTimes { get; set; } = new List<MedicationTime>();

        //public virtual ICollection<PatientVitals> PatientVitals { get; set; } = new List<PatientVitals>();
        //public virtual ICollection<TreatPatient> TreatPatients { get; set; } = new List<TreatPatient>();
        //public virtual ICollection<DoctorNotifications> DoctorNotifications { get; set; } = new List<DoctorNotifications>();

        //public virtual ICollection<CalenderNotifications> CalenderNotifications { get; set; } = new List<CalenderNotifications>();
    }
}
