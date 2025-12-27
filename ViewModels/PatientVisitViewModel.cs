using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.ViewModels
{
	public class PatientVisitViewModel
	{
		[Required]
		public int PatientId { get; set; }
		[Required]
		public DateTime VisitDate { get; set; } = DateTime.Now;
		public string? VisitType { get; set; }
		public string? Notes { get; set; }
		public bool? IsFollowUp { get; set; }

	}
}
