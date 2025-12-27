using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.ViewModels
{
	public class VisitScheduleViewModel
	{
		public int Id { get; set; }
		[Required]
		public int PatientId { get; set; }
		[Required]
		public string ScheduleType { get; set; }
		[Required]
		public DateTime ScheduledDate { get; set; }= DateTime.Now;
		public string? Reason { get; set; }
		[Required]
		public string Duration { get; set; }

		public string status { get; set; } = "Confirmed";
		public string? CancellationReason { get; set; }



	}
}
