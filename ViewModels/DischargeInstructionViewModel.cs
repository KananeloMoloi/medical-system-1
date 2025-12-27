using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.ViewModels
{
	public class DischargeInstructionViewModel
	{
		[Required]
		public int PatientId { get; set; }

		[Required]
		[StringLength(300, ErrorMessage = "Instructions cannot be longer than 300 characters.")]
		public string Instructions { get; set; }

		public string? DiagnosisSummary { get; set; }

		[DataType(DataType.Date)]
		[Display(Name = "Follow-Up Date")]
		public DateTime? FollowUpDate { get; set; }

	}
}
