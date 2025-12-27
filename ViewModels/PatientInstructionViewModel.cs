namespace WebApplicationMVC.ViewModels
{
	public class PatientInstructionViewModel
	{
		public int Id { get; set; }
		public int VisitId { get; set; }
		public string InstructionText { get; set; } = null!;
		public string? Category { get; set; }
		public string? OtherDetails { get; set; }
		public string? Status { get; set; }
		public string? CancellationReason { get; set; }
		public DateTime? ValidUntil { get; set; }
		
		
		
	}
}
