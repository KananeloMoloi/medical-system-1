using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models.Kananelo
{
	public class MedicineSchedule
	{
		[Key]
		public int ScheduleID { get; set; }
		// gets the foreign key from the employee table of the user we checking if its a nurse, Nursing sister or Doctor. Nurses in this case
		[Required]
		[ForeignKey("ApplicationUser")]
		public Guid EmployeeID { get; set; }
		// Checks if a is a nurse or nursing sister if its true then its limited to schedule 4 if false its unlimited
		

		[Required]
		[ForeignKey("Patient")]
		public int PatientId { get; set; }

		// Get patients prescriptions from the doctors
		[Required]
		[ForeignKey("PrescriptionItem")]
		public int PrescriptionId { get; set; }

		//fetch patient instructions from doctor
		[Required]
		[ForeignKey("PatientInstruction")]
		public int InstructionID { get; set; }

		public virtual ApplicationUser ApplicationUser { get; set; } = null!;
		public virtual Patient Patient { get; set; } = null!;
		public virtual PrescriptionItem PrescriptionItem { get; set; } = null!;
		public virtual PatientInstruction PatientInstruction { get; set; } = null!;

		////Test roles
		//public virtual ApplicationRole Role { get; set; } = null!;

	}
}
