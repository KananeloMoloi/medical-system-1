using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Controllers.Kananelo
{
	public class DoctorNotificationController : Controller
	{
		private readonly AppDbContext app;
		private readonly UserManager<ApplicationUser> userManager;

		public DoctorNotificationController(AppDbContext app, UserManager<ApplicationUser> userManager)
		{
			this.app = app;
			this.userManager = userManager;
		}

		public async Task<IActionResult> NotificationIndex(int? wardId, int? patientID
			, Guid? employeeID, DateTime? FilterDate, bool? Emergency)
		{
			var data = app.AskForAssistance.Include(e => e.ApplicationUser).Include(p => p.Patient)
				.Include(w => w.Ward).AsQueryable();

			if (wardId.HasValue)
			{
				data = data.Where(w => w.WardId == wardId.Value);
			}
			if (patientID.HasValue)
			{
				data = data.Where(p => p.PatientId == patientID.Value);
			}
			if (employeeID.HasValue)
			{
				data = data.Where(e => e.EmployeeID == employeeID.Value);
			}
			if (FilterDate.HasValue)
			{
				data = data.Where(d => d.CreatedAt.Date == FilterDate.Value.Date);
			}

			if (Emergency.HasValue)
			{
				data = data.Where(m => m.IsEmergency == Emergency.Value);
			}

			//emergencies
			var emergencyvalues = new SelectList(new List<object>
			{
				new { Value = "true", Text = "Emergency" },
				new { Value = "false", Text = "Non-Emergency" }
			}, "Value", "Text", Emergency.HasValue ? Emergency.Value.ToString().ToLower() : ""
			);

			ViewBag.emergency = emergencyvalues;

            var patients = await app.Patients.ToListAsync();
            if (patients == null) { return NotFound("The patients are not retrived"); }
            var employee = await app.Users.ToListAsync();
            if (employee == null) { return NotFound("The users are not retrived"); }
            ViewBag.patients = new SelectList(patients, "Id", "LastName", patientID);
            ViewBag.employees = new SelectList(employee, "Id", "LastName", employeeID);
            ViewBag.ward = new SelectList(app.Ward, "WardId", "Name", wardId);
            //var data = await app.Notifications.Include(e => e.Employee).Include(p => p.Patient)
            //	.Include(w => w.Ward)
            //	.OrderByDescending(c=> c.CreatedAt).ToListAsync();
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            ViewBag.RoleName = role?.FirstOrDefault();
            return View(data.ToList());
		}

		public async Task<IActionResult> SendNotification()
		{
            // returns the comnabination of the role plus lastname of an employee so no confusion is made
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            var roleName = role?.FirstOrDefault();
            var data = await app.Users.FirstOrDefaultAsync(e => e.Email == user.Email);
            if (data == null)
            {
                return NotFound();
            }

            ViewBag.EmployeeID = data?.Id;
            ViewBag.Employee = $"{roleName} {data?.LastName}";
			ViewBag.Role = roleName;
            //returns the first and last name of the patient combined into 1 
            var patients = await app.Patients.ToListAsync();
            if (patients == null) { return NotFound("The patients are not retrived"); }
            ViewBag.Patient = new SelectList(patients
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName }).ToList()
                , "Id", "FullName");

            ViewBag.Ward = new SelectList(app.Ward.ToList(), "WardId", "Name");
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> SendNotification(DoctorNotifications notifications)
		{
			var useremail = await userManager.GetUserAsync(User);
			if (useremail == null) { return NotFound("User Not found"); }
			var roles = await userManager.GetRolesAsync(useremail);

			var patient = await app.Patients.Include(w => w.Ward).FirstOrDefaultAsync(p => p.Id == notifications.PatientId);
			if (patient == null) { return NotFound("Patient not found"); }
			try
			{
				notifications.WardId = patient.WardId;
				notifications.CreatedAt = DateTime.Now;

				app.AskForAssistance.Add(notifications);
				await app.SaveChangesAsync();

				

				if (roles.Contains("Nurse"))
				{
					//success message
					TempData["SuccessMessage"] = "Request sent successfully!.";
					return RedirectToAction("IndexNurse", "LoggedUser");
				}
				else if (roles.Contains("Matron"))
				{
					//success message
					TempData["SuccessMessage"] = "Request sent successfully!.";
					return RedirectToAction("IndexMatron", "LoggedUser");
				}
				else
				{
					return RedirectToAction(nameof(SendNotification));
				}
			}
			catch (DbUpdateConcurrencyException)
			{
				throw;
			}
		}
	}
}
