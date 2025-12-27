using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
	public class PatientView
	{
		public Patient Patient { get; set; }
		public List<PatientVisit> Visits { get; set; }	
		public List<VisitSchedule> VisitSchedules { get; set; }
		public List<DischargeInstruction> DischargeInstructions { get; set; }
		public List<PatientInstruction> PatientInstructions { get; set; } = new();

	}
}
