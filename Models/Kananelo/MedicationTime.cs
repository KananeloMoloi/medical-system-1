using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models.Kananelo
{ 
    public class MedicationTime
    {
        [Key]
        public int TimeID { get; set; }
        // Get a Nurse responsible for distributing medication for that day
        [Required]
        [ForeignKey("ApplicationUser")]
        public Guid EmployeeID { get; set; }
       
        

        // Gets Patient Name And ward Number Through PAtientID
        [Required]
        [ForeignKey("Patient")]
        public int PatientID { get; set; }

        [Required]
        [ForeignKey("Ward")]
        public int WardId { get; set; }

		// The time a patient is supposed to be given their medicine
		[Required]
        public TimeOnly PillsTime { get; set; }

        public virtual ApplicationUser ApplicationUser { get; set; } = null!;
        public virtual Patient Patient { get; set; } = null!;
        public virtual Ward Ward { get; set; } = null!;

        
    }
}
