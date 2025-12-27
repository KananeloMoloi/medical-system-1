using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Models.Kananelo;


namespace WebApplicationMVC.Controllers.Kananelo
{
    public class PatientVitalsController : Controller
    {
        private readonly AppDbContext app;
		private readonly RoleManager<ApplicationRole>roleManager;
        private readonly UserManager<ApplicationUser> userManager;
		public readonly IWebHostEnvironment _env;

		public PatientVitalsController(AppDbContext app, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
		{
			this.app = app;
			this.roleManager = roleManager;
			this.userManager = userManager;
			_env = env;
		}




		//Return all the patients together with their vitals(change second employee to be patient Names)
		public async Task<IActionResult> IndexVitals(Guid? employeeid, int? patientid/*, int? painlevel, int? heartrate, int? temperature*/)
        {
            //var data = await app.vitals.Include(e => e.Employee).Include(p => p.Patient).ToListAsync();
            var data = app.PatientVitals.Include(e => e.ApplicationUser).Include(p => p.Patient).AsQueryable();
            if (employeeid.HasValue)
            {
                data = data.Where(e => e.EmployeeID == employeeid);
            }
			if (patientid.HasValue)
			{
				data = data.Where(p=> p.PatientID == patientid);
			}
			//if (painlevel.HasValue)
			//{
			//	data = data.Where(l=> l.PainLevel== painlevel);
			//}
			//if (heartrate.HasValue)
			//{
			//	data = data.Where(h=> h.HeartRate == heartrate);
			//}
			//if (temperature.HasValue)
			//{
			//	data = data.Where(t=> t.Temperature == temperature);
			//}
            var patients = await app.Patients.ToListAsync();
            if(patients== null) {return NotFound("The patients are not retrived");}
            var employee = await app.Users.ToListAsync();
            if (employee== null) {return NotFound("The users are not retrived");}
			ViewBag.patients = new SelectList(patients, "Id", "LastName", patientid);
			ViewBag.employees = new SelectList(employee, "Id", "LastName", employeeid);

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
        //record patient vitals
        public async Task<IActionResult> RecordPatientVitals()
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

            var createdAt = DateTime.Now;
            ViewBag.CreatedDate = createdAt.ToString("yyyy-MM-dd HH:mm");
			return View();
        }
        [HttpPost]
        public async Task<IActionResult> RecordPatientVitals(PatientVitals vitals)
        {
            try
            {
                app.Add(vitals);
                await app.SaveChangesAsync();
				//success message
				TempData["SuccessMessage"] = "Vitals added successfully!.";
				return RedirectToAction(nameof(IndexVitals));
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }
        // Edit the patients vitals
        public async Task<IActionResult> EditPatientVitals(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var data = await app.PatientVitals.Include(e=> e.ApplicationUser).FirstOrDefaultAsync(d=> d.VitalsID == id);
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
        public async Task<IActionResult> EditPatientVitals(int? id, PatientVitals vitals)
        {
            if(id==null)
            {
                return NotFound();
            }
            Console.WriteLine(vitals.EmployeeID);
            try
            {
                app.Update(vitals);
                await app.SaveChangesAsync();
				//success message
				TempData["SuccessMessage"] = "Vitals Edited successfully!.";
				return RedirectToAction(nameof(IndexVitals));
            }
            catch(DbUpdateConcurrencyException)
            {
                throw;
            }
        }
		// test patient vitals chart
		public IActionResult Index(int patientId)
		{
			var patient = app.Patients.FirstOrDefault(p => p.Id == patientId);
			if (patient == null) return NotFound();

			ViewBag.PatientId = patientId;
			ViewBag.PatientName = $"{patient.FirstName} {patient.LastName}";
			return View();
		}

		[HttpGet]
		public IActionResult GetVitalsData(int patientId, string metric)
		{
			var vitals = app.PatientVitals
				.Where(v => v.PatientID == patientId)
				.OrderBy(v => v.VitalsID)
				.ToList();

			var data = vitals.Select((v, i) => new
			{
				Reading = $"Reading {i + 1}",
				Value = metric switch
				{
					"Temperature" => v.Temperature,
					"HeartRate" => v.HeartRate,
					"RaspiratoryRate" => v.RaspiratoryRate,
					"SystolicBp" => v.SystolicBp,
					"DiastolicBp" => v.DiastolicBp,
					"OxygenSaturation" => v.OxygenSaturation,
					"PainLevel" => v.PainLevel,
					"BloodGlueCose" => v.BloodGlueCose,
					_ => 0
				}
			});

			return Json(data);
		}

		public IActionResult DownloadVitalsPdf(int id)
		{
			var patient = app.Patients
				.Include(p => p.Ward)
				.FirstOrDefault(p => p.Id == id);

			if (patient == null)
				return NotFound();

			var vitals = app.PatientVitals
				.Where(v => v.PatientID == id)
				.Select(v => new
				{
					v.Temperature,
					v.HeartRate,
					v.RaspiratoryRate,
					v.SystolicBp,
					v.DiastolicBp,
					v.OxygenSaturation,
					v.PainLevel,
					v.BloodGlueCose
				})
				.FirstOrDefault();

			if (vitals == null)
				return NotFound("No vitals found for this patient.");

			using (var ms = new MemoryStream())
			{
				var doc = new Document(PageSize.A4, 50, 50, 80, 50);
				PdfWriter.GetInstance(doc, ms).CloseStream = false;
				doc.Open();

				// ===== HEADER =====
				var headerTable = new PdfPTable(2);
				headerTable.WidthPercentage = 100;
				headerTable.SetWidths(new float[] { 70f, 30f });

				// Logo
				//string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets","img","Logos", "transparentlogo.jpg");
				string logoPath = Path.Combine(_env.WebRootPath, "assets", "img", "Logos", "transparentlogo.png");
				if (System.IO.File.Exists(logoPath))
				{
					var logo = iTextSharp.text.Image.GetInstance(logoPath);
					logo.ScaleToFit(100f, 70f);
					logo.Alignment = Element.ALIGN_CENTER;

					PdfPCell logoCell = new PdfPCell(logo);
					logoCell.Border = Rectangle.NO_BORDER;
					logoCell.HorizontalAlignment = Element.ALIGN_CENTER;
					headerTable.AddCell(logoCell);
				}
				else
				{
					headerTable.AddCell(new PdfPCell(new Phrase("Hospital Logo")) { Border = Rectangle.NO_BORDER });
				}

				// Date (right side)
				var dateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd MMM yyyy HH:mm"),
					FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL, new BaseColor(100, 100, 100))));
				dateCell.Border = Rectangle.NO_BORDER;
				dateCell.HorizontalAlignment = Element.ALIGN_RIGHT;
				dateCell.VerticalAlignment = Element.ALIGN_TOP;
				headerTable.AddCell(dateCell);

				doc.Add(headerTable);
				doc.Add(new Paragraph("\n"));

				// ===== TITLE =====
				var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(0, 0, 0));
				var title = new Paragraph("Patient Vitals Report", titleFont);
				title.Alignment = Element.ALIGN_CENTER;
				doc.Add(title);
				doc.Add(new Paragraph("\n"));

				// ===== PATIENT INFO =====
				var infoTable = new PdfPTable(1);
				infoTable.WidthPercentage = 70;
				infoTable.HorizontalAlignment = Element.ALIGN_CENTER;

				var infoText = $"Name: {patient.FirstName} {patient.LastName}\n" +
							   $"Gender: {patient.Gender}\n" +
							   $"Contact: {patient.ContactNumber}\n" +
							   $"Ward: {patient.Ward?.Name ?? "N/A"}";

				var infoCell = new PdfPCell(new Phrase(infoText,
					FontFactory.GetFont(FontFactory.HELVETICA, 11, new BaseColor(0, 0, 0))));
				infoCell.Border = Rectangle.NO_BORDER;
				infoCell.PaddingBottom = 10;
				infoCell.HorizontalAlignment = Element.ALIGN_CENTER;
				infoTable.AddCell(infoCell);
				doc.Add(infoTable);
				doc.Add(new Paragraph("\n"));

				// ===== VITALS TABLE =====
				var sectionTitle = new Paragraph("All Recorded Patient Vitals",
					FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13, new BaseColor(0, 0, 0)));
				sectionTitle.Alignment = Element.ALIGN_CENTER;
				doc.Add(sectionTitle);
				doc.Add(new Paragraph(" "));

				// Get all readings instead of one
				var vitalsList = app.PatientVitals
					.Where(v => v.PatientID == id)
					.OrderBy(v => v.VitalsID) // optional, ensures consistent order
					.Select(v => new
					{
						v.Temperature,
						v.HeartRate,
						v.RaspiratoryRate,
						v.SystolicBp,
						v.DiastolicBp,
						v.OxygenSaturation,
						v.PainLevel,
						v.BloodGlueCose
					})
					.ToList();

				if (!vitalsList.Any())
				{
					doc.Add(new Paragraph("No vitals found for this patient."));
				}
				else
				{
					// Create a wider table to hold all readings
					var table = new PdfPTable(1 + vitalsList.Count); // 1 column for label + N readings
					table.WidthPercentage = 100;

					// Table header row
					var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
					var cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
					var headerColor = new BaseColor(230, 230, 250);

					// First header cell (labels)
					var firstHeader = new PdfPCell(new Phrase("Vital Type", headerFont))
					{
						BackgroundColor = headerColor,
						HorizontalAlignment = Element.ALIGN_CENTER
					};
					table.AddCell(firstHeader);

					// Add dynamic headers for each reading
					int readingNumber = 1;
					foreach (var v in vitalsList)
					{
						var readingHeader = new PdfPCell(new Phrase($"Reading {readingNumber++}", headerFont))
						{
							BackgroundColor = headerColor,
							HorizontalAlignment = Element.ALIGN_CENTER
						};
						table.AddCell(readingHeader);
					}

					// Helper function to add one row of values
					void AddRow(string label, Func<dynamic, string> selector)
					{
						var labelCell = new PdfPCell(new Phrase(label, headerFont))
						{
							BackgroundColor = headerColor,
							Padding = 5
						};
						table.AddCell(labelCell);

						foreach (var v in vitalsList)
						{
							var valueCell = new PdfPCell(new Phrase(selector(v), cellFont))
							{
								Padding = 5,
								HorizontalAlignment = Element.ALIGN_CENTER
							};
							table.AddCell(valueCell);
						}
					}

					// Add rows for each vital type
					AddRow("Temperature (°C)", v => v.Temperature.ToString());
					AddRow("Heart Rate (bpm)", v => v.HeartRate.ToString());
					AddRow("Respiratory Rate (breaths/min)", v => v.RaspiratoryRate.ToString());
					AddRow("Blood Pressure (Sys/Dia)", v => $"{v.SystolicBp}/{v.DiastolicBp}");
					AddRow("Oxygen Saturation (%)", v => v.OxygenSaturation.ToString());
					AddRow("Pain Level (0–10)", v => v.PainLevel.ToString());
					AddRow("Blood Glucose (mg/dL)", v => v.BloodGlueCose.ToString());

					
					doc.Add(table);
				}

				// ===== FOOTER =====
				var footer = new Paragraph("Generated by Ward Management System",
					FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 9, new BaseColor(100, 100, 100)));
				footer.Alignment = Element.ALIGN_CENTER;
				doc.Add(footer);

				doc.Close();
				ms.Position = 0;

				return File(ms.ToArray(), "application/pdf",
					$"Vitals_{patient.FirstName}_{patient.LastName}.pdf");
			}
		}
	}
}
