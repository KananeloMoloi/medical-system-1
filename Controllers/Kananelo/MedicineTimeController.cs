using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Models.Kananelo;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApplicationMVC.Controllers.Kananelo
{
    public class MedicineTimeController : Controller
    {
        private readonly AppDbContext app;
        private readonly UserManager<ApplicationUser> userManager;

		public MedicineTimeController(AppDbContext app, UserManager<ApplicationUser> userManager)
		{
			this.app = app;
			this.userManager = userManager;
		}


		//Gets the employee that is supposed to give ot medicine and the patient to receive ( change the second employee to patient)
		public async Task<IActionResult> IndexTime(int? patientid, Guid? employeeid, int? wardid/*, TimeOnly? time*/)
        {
            var data = app.MedicationTime.Include(e => e.ApplicationUser)
                .Include(p => p.Patient)
                .ThenInclude(w => w.Ward)
                .AsQueryable();
            if (patientid.HasValue)
            {
                data = data.Where(p => p.PatientID == patientid);
            }
            if (employeeid.HasValue)
            {
                data = data.Where(e => e.EmployeeID == employeeid);
            }
            if (wardid.HasValue)
            {
                data = data.Where(w => w.WardId == wardid);
            }
            //if (time.HasValue)
            //{
            //    data = data.Where(t => t.PillsTime == time);
            //}
            //var data = await app.mediceniTimes.Include(e=> e.Employee).Include(p=> p.Patient).ThenInclude(w=> w.Ward).ToListAsync();
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            var patients = await app.Patients.ToListAsync();
            if (patients == null) { return NotFound("The patients are not retrived"); }
            var employee = await app.Users.ToListAsync();
            if (employee == null) { return NotFound("The users are not retrived"); }
            ViewBag.patients = new SelectList(patients, "Id", "LastName", patientid);
            ViewBag.employees = new SelectList(employee, "Id", "LastName", employeeid);
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            var roleName = role?.FirstOrDefault();
            ViewBag.Role = roleName;
            ViewBag.ward = new SelectList(app.Ward, "WardId", "Name", wardid);
            //ViewBag.time = new SelectList(app.MedicationTime, "TimeID", "PillsTime", time);

            return View(await data.ToListAsync());
        }
        //Edit and add the given time slot only by admin

        //add
        public async Task<IActionResult> AddMedicinetime()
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

            //returns the first and last name of the patient combined into 1 

            ViewBag.Patient = new SelectList(app.Patients
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName }).ToList()
                , "Id", "FullName");
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> AddMedicinetime(MedicationTime mediceniTime)
        {
            //checks the the patient id if its correct 
            var patient = await app.Patients.FirstOrDefaultAsync(p=> p.Id == mediceniTime.PatientID);
            if (patient == null) return NotFound("PatientId doesn't exist");
            //map the ward id correctly so it assigns it with the one associated with the patient
			mediceniTime.WardId = patient.WardId;
			try
            {
				
				app.Add(mediceniTime);
                await app.SaveChangesAsync();
				//success message
				TempData["SuccessMessage"] = "Time Added successfully!.";
				return RedirectToAction(nameof(IndexTime));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }
        //edit
        public async Task<IActionResult> EditMedicineTime(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var data = await app.MedicationTime.Include(e => e.ApplicationUser).Include(p => p.Patient).FirstOrDefaultAsync(i => i.TimeID == id);
            if (data == null)
            {
                return NotFound();
            }

            //Role getting
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            var roleName = role?.FirstOrDefault();
            // returns the comnabination of the role plus lastname of an employee so no confusion is made
            var listEmployees = app.MedicationTime.Select(e => new SelectListItem
			{
				// code converts the role and the employee into 1 select so confusion is not made making choosing easy
				// helped by chatgpt to apply it well
				Value = e.ApplicationUser.Id.ToString(),
				Text = roleName + " " + e.ApplicationUser.LastName // need to map Role
			}).ToList();
			ViewBag.Employee = listEmployees;

			//returns the first and last name of the patient combined into 1 
			var listPatients = app.Patients.Select(p => new SelectListItem
			{
				Value = p.Id.ToString(),
				Text = p.FirstName + " " + p.LastName
			}).ToList();
			ViewBag.Patient = listPatients;
			return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> EditMedicineTime(int? id, MedicationTime mediceni)
        {
            if (id == null)
            {
                return NotFound();
            }
			// Fetch existing record (tracked)
			var existing = await app.MedicationTime
				.Include(e => e.ApplicationUser)
				.Include(p => p.Patient)
				.FirstOrDefaultAsync(i => i.TimeID == id);

            if (existing == null)
            {
                return NotFound();
            }
			// Check if the patient exists
			var patient = await app.Patients.FirstOrDefaultAsync(p => p.Id == mediceni.PatientID);
			if (patient == null)
				return NotFound("PatientId doesn't exist");

			// Update fields you want to allow editing
			existing.PillsTime = mediceni.PillsTime;
			existing.EmployeeID = mediceni.EmployeeID;
			existing.PatientID = mediceni.PatientID;
			existing.WardId = patient.WardId;
			try
            {
                
                 await app.SaveChangesAsync();
				//success message
				TempData["SuccessMessage"] = "Time Edited successfully!.";
				return RedirectToAction(nameof(IndexTime));
            }
            catch (DbUpdateConcurrencyException)
            {
               throw;
            }
            
            
        }
    }
}
