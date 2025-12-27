
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        // Extended properties
        [Required, StringLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Last Name cannot exceed 50 characters")]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";


        public DateTime? DateOfBirth { get; set; }
        public DateTime? LastLogin { get; set; }
        public bool IsActive { get; set; }

        //Audit Columns
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [StringLength(100)]
        public string? Specialty { get; set; }
        [Display(Name = "Medical Speciality")]

        // Navigation property for one-to-many relationsip
        public virtual List<Address>? Addresses { get; set; }

        // Angie
        public ICollection<Patient>? Patients { get; set; }

        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
        public ICollection<StockRequest> StockRequestsMade { get; set; } = new List<StockRequest>();
        public ICollection<StockRequest> StockRequestsProcessed { get; set; } = new List<StockRequest>();
        public ICollection<DispenseRecord> DispenseRecords { get; set; } = new List<DispenseRecord>();
        public ICollection<PatientVisit> PatientVisits { get; set; } = new List<PatientVisit>();
        public ICollection<PatientInstruction> PatientInstructions { get; set; } = new List<PatientInstruction>();
        public ICollection<VisitProcedure> VisitProcedures { get; set; } = new List<VisitProcedure>();
        public ICollection<PatientMovement> PatientMovement { get; set; } = new List<PatientMovement>();
        public ICollection<VisitSchedule> VisitSchedules { get; set; } = new List<VisitSchedule>();

        //Kananelo
        public virtual ICollection<AdministerMedication> AdministerMedications { get; set; } = new List<AdministerMedication>();
        public virtual ICollection<MedicationTime> MedicationTimes { get; set; } = new List<MedicationTime>();
        public virtual ICollection<MedicineSchedule> MedicineSchedules { get; set; } = new List<MedicineSchedule>();
        public virtual ICollection<PatientVitals> PatientVitals { get; set; } = new List<PatientVitals>();
		public virtual ICollection<TreatPatient> TreatPatients { get; set; } = new List<TreatPatient>();
        public virtual ICollection<DoctorNotifications> DoctorNotifications { get; set; } = new List<DoctorNotifications>();
	}
}
