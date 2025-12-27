using WebApplicationMVC.Data;
using WebApplicationMVC.Models.Kananelo;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers.Kananelo
{
    public class HomAdministerMedsController : Controller
    {
        private readonly AppDbContext app;
        private readonly UserManager<ApplicationUser> userManager;

        public HomAdministerMedsController(AppDbContext app, UserManager<ApplicationUser> userManager)
        {
            this.app = app;
            this.userManager = userManager;
        }

        public async Task< IActionResult> AdministerIndex(Guid? employeeId, int? patientId, int? medicationId)
        {
            var data = app.AdministerMedications
                .Include(e => e.ApplicationUser)
                .Include(p => p.Patient)
                .Include(m=> m.Medication)
                .AsQueryable();

            if (employeeId.HasValue)
            {
                data = data.Where(e => e.EmployeeID == employeeId);
            }
            if (patientId.HasValue)
            {
                data = data.Where(p => p.PatientId == patientId);
            }
            if (medicationId.HasValue)
            {
                data = data.Where(m => m.Medication.Id == medicationId);
            }
            var patients = await app.Patients.ToListAsync();
            if (patients == null) { return NotFound("The patients are not retrived"); }
            var employee = await app.Users.ToListAsync();
            if (employee == null) { return NotFound("The users are not retrived"); }
            var medications = await app.Medication.ToListAsync();
            if(medications == null) { return NotFound("No medications found"); }
            ViewBag.patients = new SelectList(patients, "Id", "LastName", patientId);
            ViewBag.employees = new SelectList(employee, "Id", "LastName", employeeId);

            ViewBag.medications = new SelectList(medications, "Id", "Name", medicationId);
            //role names
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            ViewBag.RoleName = role?.FirstOrDefault();
            var result = await data.ToListAsync();
            ViewBag.MedicationGiven = new SelectList(app.Medication, "Id", "Name");

			return View(result);
        }


        // Add Medications given To patients
        public async Task<IActionResult> AdMinisterMeds()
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
            var patients = await app.Patients.ToListAsync();
            if (patients == null) { return NotFound("The patients are not retrived"); }
            ViewBag.Patient = new SelectList(patients
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName }).ToList()
                ,"Id", "FullName");
            
            var medications = await app.Medication.ToListAsync();
            if (User.IsInRole("Nurse"))
            {
                medications = medications.Where(m => m.Strength <= 4).ToList();
            }
            else if ( User.IsInRole("Doctor") || User.IsInRole("Matron"))
            {
               
            }
            ViewBag.Medications = medications;

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AdMinisterMeds(AdministerMedication administer)
        {
            try
            {
                app.AdministerMedications.Add(administer);
                await app.SaveChangesAsync();
				//success message
				TempData["SuccessMessage"] = "Admited successfully!.";
				return RedirectToAction(nameof(AdministerIndex));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }

        public async Task<IActionResult> EditAdministered (int? id)
        {
            if (id == null) { return NotFound("Patient And Medications not found"); }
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
            var patients = await app.Patients.ToListAsync();
            if (patients == null) { return NotFound("The patients are not retrived"); }
            var listPatients = new SelectList(patients
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName }).ToList()
                , "Id", "FullName");
            //var listPatients = app.Patients.Select(p => new SelectListItem
            //{
            //    Value = p.Id.ToString(),
            //    Text = p.FirstName + " " + p.LastName
            //}).ToList();
            ViewBag.Patient = listPatients;
            var medications = await app.Medication.ToListAsync();
			if (User.IsInRole("Nurse"))
			{
				medications = medications.Where(m => m.Strength <= 4).ToList();
			}
			else if (User.IsInRole("Doctor") || User.IsInRole("Matron"))
			{
				medications = medications.ToList();
			}
			ViewBag.Medications = medications;

			var users = await app.AdministerMedications.Include(e => e.ApplicationUser).Include(p => p.Patient).FirstOrDefaultAsync(a => a.AdMinisterID == id);
            if (users == null) { return NotFound(); } 
            return View(users);
        }
        [HttpPost]
        public async Task<IActionResult> EditAdministered(int? id, AdministerMedication administer)
        {
            if(id== null) { return NotFound(); }
            try
            {
                app.Update(administer);
                await app.SaveChangesAsync();
				//success message
				TempData["SuccessMessage"] = "Edited successfully!.";
				return RedirectToAction(nameof(AdministerIndex));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }
    }
}
