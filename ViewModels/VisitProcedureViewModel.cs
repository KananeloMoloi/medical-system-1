using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
	public class VisitProcedureViewModel
	{
		// For associating the new procedure
		public int VisitId { get; set; }

		public int PatientId { get; set; }

		// Form fields
		public string ProceduralName { get; set; }
		public string? CustomProcedureName { get; set; }
		public string? Details { get; set; }
		public DateTime? TimePerformed { get; set; }  // let the user choose or default to now

		// Display-only (not posted by the form, but used in the view)
		public string? PatientName { get; set; }
		public DateTime VisitDate { get; set; }

		// For displaying existing procedures in the table
		public List<VisitProcedure> Procedures { get; set; } = new();

	}
}
