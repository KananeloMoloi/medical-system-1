using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Models.Kananelo;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace WebApplicationMVC.Controllers.Kananelo
{
    
    public class PatientTreatmentController : Controller
    {
        private readonly AppDbContext app;
        private readonly UserManager<ApplicationUser> userManager;

		public PatientTreatmentController(AppDbContext app, UserManager<ApplicationUser> userManager)
		{
			this.app = app;
			this.userManager = userManager;
		}

		public async Task<IActionResult> PatientTreatmentIndex(int? patientid, Guid? employeeid/*, string? treatment, DateOnly? treatmentdate*/)
        {
            //var data = await app.PatientTreatments.Include(e => e.Employee).Include(p => p.Patient).ToListAsync();
            var data = app.TreatPatients.Include(e => e.ApplicationUser).Include(p => p.Patient).AsQueryable();
            if (patientid.HasValue)
            {
                data = data.Where(p => p.PatienId == patientid);
            }
            if (employeeid.HasValue)
            {
                data = data.Where(e => e.EmployeeID == employeeid);
            }
            //if (treatment != null)
            //{
            //    data = data.Where(t => t.TreatmentType == treatment);
            //}
            //if (treatmentdate.HasValue)
            //{
            //    data = data.Where(td => td.TreatmentDate == treatmentdate);
            //}

            var patients = await app.Patients.ToListAsync();
            if (patients == null) { return NotFound("The patients are not retrived"); }
            var employee = await app.Users.ToListAsync();
            if (employee == null) { return NotFound("The users are not retrived"); }
            ViewBag.patients = new SelectList(patients, "Id", "LastName", patientid);
            ViewBag.employees = new SelectList(employee, "Id", "LastName", employeeid);

            //ViewBag.treatmenttype = new SelectList(app.TreatPatients, "TreatmentId", "TreatmentType", treatment);
            //ViewBag.treatmentdate = new SelectList(app.TreatPatients, "TreatmentId", "TreatmentDate", treatmentdate);

            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            ViewBag.RoleName = role?.FirstOrDefault();

            return View(await data.ToListAsync());
        }
        // add treatment
        public async Task<IActionResult> Addtreatment()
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
                , "Id", "FullName");


            var treatmenttypes = new List<string>
            { "ChangeIvDrip", "Give medication", "Monitoring side effects",
                "Monitoring vital signs", "Blood transfutions", "Physical theraphy assistance",
                "Providing oxygen","Patient hygine and personal care","Pain management",
                "Health education and counseling"
            };
            ViewBag.TreatmentType = new SelectList( treatmenttypes);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Addtreatment(TreatPatient treatment)
        {
            try
            {
                app.Add(treatment);
                await app.SaveChangesAsync();
				//success message
				TempData["SuccessMessage"] = "Treatment added successfully!.";
				return RedirectToAction(nameof(PatientTreatmentIndex));

            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }
        // edit treatment
        public async Task<IActionResult> EditTreatment(int?id)
        {
            if (id == null)
            {
                return NotFound();
            }
            // returns the comnabination of the role plus lastname of an employee so no confusion is made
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

            var treatmenttypes = new List<string>
            { "ChangeIvDrip", "Give medication", "Monitoring side effects",
                "Monitoring vital signs", "Blood transfutions", "Physical theraphy assistance",
                "Providing oxygen","Patient hygine and personal care","Pain management",
                "Health education and counseling"
            };
            ViewBag.TreatmentType = new SelectList(treatmenttypes);


            var data = await app.TreatPatients.Include(e => e.ApplicationUser).Include(p => p.Patient).FirstOrDefaultAsync(p=> p.TreatmentId == id);
            return View(data);

        }
        [HttpPost]
        public async Task<IActionResult> EditTreatment(int? id,TreatPatient treatment)
        {
            if(id == null)
            {
                return NotFound("Treatment not found!");
            }
            try
            {
                app.Update(treatment);
                await app.SaveChangesAsync();
				//success message
				TempData["SuccessMessage"] = "Treatment Edited successfully!.";
				return RedirectToAction(nameof(PatientTreatmentIndex));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }
    }
}
