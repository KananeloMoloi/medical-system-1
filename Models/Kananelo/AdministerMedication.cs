using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models.Kananelo
{
	public class AdministerMedication
	{
		[Key]
		public int AdMinisterID { get; set; }

		[Required]
		[ForeignKey("Patient")]
		public int PatientId { get; set; }

		[Required]
		[ForeignKey("ApplicationUser")]
		public Guid EmployeeID { get; set; }

		//[Required]
		//[ForeignKey("WardMedication")]
		//public int WardMedicationId { get; set; }

        [Required]
        [ForeignKey("Medication")]
        public int MedicationId { get; set; }

        [Required]
		//Date issued
		public DateOnly Date { get; set; }


		public virtual Patient Patient { get; set; } = null!;
		public virtual ApplicationUser ApplicationUser { get; set; } = null!;	
		//public virtual WardMedication WardMedication { get; set; } = null!;

		public virtual Medication Medication { get; set; }= null!;

		////Test Role
		//public virtual ApplicationRole Role { get; set; } = null!;
	}
}
