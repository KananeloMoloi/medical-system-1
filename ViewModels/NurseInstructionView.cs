using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
	public class NurseInstructionView
	{
		public Patient Patient { get; set; }
		public List<PatientVisit> Visits { get; set; }
		public List<PatientInstruction> Instructions { get; set; }

	}
}
