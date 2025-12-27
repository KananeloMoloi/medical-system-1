using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels; // Add this using directive if AppDbContext is in this namespace

namespace WebApplicationMVC.Controllers
{
	public class VisitController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;
		public VisitController(AppDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		//This method displays a list of all Patients
		public async Task<IActionResult> Index()
		{
			var patients= await _context.Patients.
				Where(p=>p.IsActive).
				ToListAsync();
			return View(patients);

		}

		//This method is to search for a specific Patient by their first or last name
		public async Task<IActionResult> Search(string query)
		{
			if (string.IsNullOrEmpty(query))
			{
				return RedirectToAction("Index");
			}

			var patients = await _context.Patients
				.Where(p => p.FirstName.Contains(query) ||
				p.LastName.Contains(query))
				.ToListAsync();
			return View("Index", patients);
		}

		//This method is to view the details of a specific Patient
		public async Task<IActionResult> Details(int id)
		{
			var patient = await _context.Patients
				.FirstOrDefaultAsync(p => p.Id == id);

			if (patient == null)
			{
				return NotFound();
			}
			var visits = await _context.PatientVisit.
				Where(v => v.PatientId == id && v.IsDeleted)
				.Include(v => v.VisitProcedures)
				.Include(v => v.Patient)
				.OrderByDescending(v => v.VisitDate).
				ToListAsync();


			var vm = new PatientView
			{
				Patient = patient,
				Visits = visits
			};

			return View(vm);
		}
		public async Task<IActionResult> Create(int id)
		{
			var patient = await _context.Patients.FindAsync(id);
			if (patient == null) return NotFound();

			var viewModel = new PatientVisitViewModel
			{
				PatientId = patient.Id,
				VisitDate = DateTime.Now
			};

			ViewBag.Patient = patient; // optional for display
			return View(viewModel);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(PatientVisitViewModel vm)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user == null)
			{
				ModelState.AddModelError("", "You must be logged in as a doctor.");
				return View(vm);
			}

			if (!ModelState.IsValid)
			{
				return View(vm);
			}

			var visit = new PatientVisit
			{
				PatientId = vm.PatientId,
				VisitDate = vm.VisitDate,
				VisitType = vm.VisitType,
				Notes = vm.Notes,
				IsFollowUp = vm.IsFollowUp,
				DoctorId = user.Id
			};

			try
			{
				_context.PatientVisit.Add(visit);
				await _context.SaveChangesAsync();

				TempData["SuccessMessage"] = "Visit successfully added!";
				return RedirectToAction("Details", "Visit", new { id = vm.PatientId });
			}
			catch (DbUpdateConcurrencyException)
			{
				ModelState.AddModelError("", "Unable to save changes. Try again.");
			}

			return View(vm);
		}


		public async Task<IActionResult> Edit(int id)
		{
			var visit = await _context.PatientVisit.FindAsync(id);
			if (visit == null) return NotFound();

			var model = new PatientVisitViewModel
			{
				PatientId = visit.PatientId,
				VisitDate = visit.VisitDate,
				VisitType = visit.VisitType,
				Notes = visit.Notes,
				IsFollowUp = visit.IsFollowUp
			};

			return View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, PatientVisitViewModel model)
		{
			var visit = await _context.PatientVisit.FindAsync(id);
			if (visit == null) return NotFound();

			visit.VisitDate = model.VisitDate;
			visit.VisitType = model.VisitType;
			visit.Notes = model.Notes;
			visit.IsFollowUp = model.IsFollowUp;

			await _context.SaveChangesAsync();
			TempData["SuccessMessage"] = "Visit successfully updated!";
			return RedirectToAction("Details", new { id = model.PatientId });
		}
		public async Task<IActionResult> Delete(int id)
		{
			var visit = await _context.PatientVisit
				.Include(v => v.Patient)
				.FirstOrDefaultAsync(v => v.Id == id);

			if (visit == null) return NotFound();

			return View(visit); // Show confirmation view
		}
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> SotfDelete(int id)
		{
			var visit = await _context.PatientVisit.FindAsync(id);
			if (visit == null)
			return NotFound();

				visit.IsDeleted = false;
			_context.PatientVisit.Update(visit);
			await _context.SaveChangesAsync();
				TempData["DeleteMessage"] = "Visit successfully deleted!";
				return RedirectToAction("Details", new { id = visit.PatientId });
		}

        // Helper method to get the current logged-in doctor's ID
        private Guid GetCurrentDoctorId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userId, out var doctorId))
            {
                return doctorId;
            }
            throw new InvalidOperationException("Unable to determine current doctor ID.");
        }
    }
}
