using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
	public class DocDashboardController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;
		public DocDashboardController(AppDbContext context,UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index()
		{
			//
			var user = await _userManager.GetUserAsync(User);
			string fullName = $"{user.FirstName} {user.LastName}";

			//Displays visit schedules are Is Deleted = true
			var visits = await _context.VisitSchedule
				.Where(v => v.IsDeleted)
				.ToListAsync();

			//Displays patients counts based on Is Active = true
			var patients = await _context.Patients
				.Where(p => p.IsActive)
				.ToListAsync();



			// Get all instructions with their visit and patient info
					var instructions = await _context.PatientInstruction
			.Where(pi => pi.IsDeleted
				&& pi.Status != "Completed"
				&& pi.Visit.Patient.IsActive)
			.Include(pi => pi.Visit)
				.ThenInclude(v => v.Patient)
			.OrderByDescending(pi => pi.CreatedAt)
			.ToListAsync();

			//Get discharge instructions
			var readyForDischargePatients = await _context.Patients
			.Include(p => p.DischargeInstructions)
			.Where(p => p.Status == "ReadyForDischarge" && p.IsActive)
			.ToListAsync();
			ViewBag.ReadyForDischargePatients = readyForDischargePatients;

			var model = new DashBoardViewModel
			{
				// Patient counts
				TotalPatients = patients.Count(),
				ActivePatients = patients.Count(p => p.Status == "Admitted"),
				DischargedPatients = patients.Count(p => p.Status == "Discharged"),


				// Pie chart data
				ConfirmedVisits = visits.Count(v => v.status == "Confirmed"),
				ScheduledVisits = visits.Count(v => v.status == "Scheduled"),
				CompletedVisits = visits.Count(v => v.status == "Completed"),
				CancelledVisits = visits.Count(v => v.status == "Cancelled"),


				// Recent Instructions
				PatientInstructions = instructions,

				  UserFullName = fullName

			};

			return View(model);
		}

		

	}
}
