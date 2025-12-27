using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Models.Kananelo;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationMVC.Controllers.Kananelo
{
    public class MedicineScheduleController : Controller
    {
        private readonly AppDbContext app;
        private readonly UserManager<ApplicationUser> userManager;

        public MedicineScheduleController(AppDbContext app, UserManager<ApplicationUser> userManager)
        {
            this.app = app;
            this.userManager = userManager;
        }


        //displays the role of an employee and the allowed medicine to give
        public async Task<IActionResult> IndexSchedule()
        {
            var user = await userManager.GetUserAsync(User);
            if(user == null)
            {
                return NotFound();
            }
        
            //roles
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            ViewBag.RoleName = role?.FirstOrDefault();

            var data = await app.Users.FirstOrDefaultAsync(e => e.Email == user.Email);
            if(data == null)
            {
                return NotFound();
            }
            return View(data);
        }
        //Add schedule
        public async Task<IActionResult> AddScheduleLevel()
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
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddScheduleLevel(MedicineSchedule schedule)
        {
            try
            {
                app.Add(schedule);
                await app.SaveChangesAsync();
                return RedirectToAction(nameof(IndexSchedule));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }
        // check the level of medication schedule to see if it needs to be a prescription or not 
        public async Task<IActionResult> Prescription(Guid? employeeId, int? patientId, string? prescriptions)
        {
            var info = app.MedicineSchedules
                .Include(e => e.ApplicationUser)
                .Include(p => p.Patient)
                .AsQueryable();

            if (patientId.HasValue)
            {
                info = info.Where(p => p.PatientId == patientId.Value);
            }
            if (employeeId.HasValue)
            {
                info = info.Where(e => e.EmployeeID == employeeId.Value);
            }
            if (prescriptions != null)
            {
                info = info.Where(p => p.PrescriptionItem.WardMedication.Medication.Name == prescriptions);
            }

			//var info = await app.schedules
			//    .Include(e => e.Employee)
			//    .Include(i => i.DoctorsInstructions)
			//    .Include(p => p.Patient)
			//    .ToListAsync();
            ViewBag.patients = new SelectList(app.Patients, "Id", "LastName", patientId);
            ViewBag.employees = new SelectList(app.Users, "Id", "LastName", employeeId);
            ViewBag.prescriptions = new SelectList(app.PrescriptionItem, "Id", "Frequency", prescriptions);

            var infoList = await info.ToListAsync();
            return View(infoList);
        }
         public async Task<IActionResult> ViewPrescription(int? id)
        {
            if (id == null)
            {
                return NotFound("Prescription Does Not exist");
            }
            var data = await app.MedicineSchedules.Include(p => p.Patient).Include(e => e.ApplicationUser).Include(i=> i.PatientInstruction).FirstOrDefaultAsync(e => e.ScheduleID == id);
            if(data== null)
            {
                return NotFound("Prescription of this Patient Not found");
            }
            //role name
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }
            var role = await userManager.GetRolesAsync(user);
            if (role == null) { return NotFound(); }
            ViewBag.RoleName = role?.FirstOrDefault();
            return View(data);
         }
        public async Task<IActionResult> AddPrescription()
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
        public async Task<IActionResult> AddPrescription(MedicineSchedule schedule)
        {
            try
            {
                app.Add(schedule);
                await app.SaveChangesAsync();
                return RedirectToAction(nameof(Prescription));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }

       
    }
}
