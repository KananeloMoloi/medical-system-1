using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.ViewModels
{
	public class PatientInstructionCreateViewModel
	{
		[Required]
		public int VisitId { get; set; }

		[Required]
		public string InstructionText { get; set; } = null!;

		public string? Category { get; set; }

		public string? OtherDetails { get; set; }

		public string? CancellationReason { get; set; }

		public DateTime? ValidUntil { get; set; }

	}
}
