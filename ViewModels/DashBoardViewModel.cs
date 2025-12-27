using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
	public class DashBoardViewModel
	{
		public int TotalPatients { get; set; }
		public int ActivePatients { get; set; }
		public int DischargedPatients { get; set; }

		// Pie chart data
		public int ConfirmedVisits { get; set; }
		public int ScheduledVisits { get; set; }
		public int CompletedVisits { get; set; }
		public int CancelledVisits { get; set; }

		
		// Panel data
		public List<PatientInstruction> PatientInstructions { get; set; } = new();

		// Add this property
		public string UserFullName { get; set; } = string.Empty;
	}
}
