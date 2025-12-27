using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using System.Data;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
	public class VisitScheduleController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;
		public readonly IWebHostEnvironment _env;

		public VisitScheduleController(AppDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
		{
			_context = context;
			_userManager = userManager;
			_env = env;
		}

		//Display list of Patients list
		public async Task<IActionResult> Index()
		{
			var patients = await _context.Patients
				.Where(p=> p.IsActive)
				.ToListAsync();
			return View(patients);
		}

		//Search for a specific Patient by their first or last name
		public async Task<IActionResult> Search(string query)
		{
			if (string.IsNullOrEmpty(query))
			{
				return RedirectToAction("Index");
			}
			var patients = await _context.Patients
				.Where(p => p.FirstName.Contains(query) || p.LastName.Contains(query))
				.ToListAsync();
			return View("Index", patients);
		}

		//View the details of a specific Patient
		public async Task<IActionResult> Details(int id)
		{
			var patient = await _context.Patients
				.FirstOrDefaultAsync(p => p.Id == id);
			if (patient == null)
			{
				return NotFound();
			}
			var visitSchedules = await _context.VisitSchedule
				.Where(vs => vs.PatientId == id && vs.IsDeleted)
				.Include(vs => vs.Patient)
				//.OrderByDescending(vs => vs.ScheduledDate)
				.ToListAsync();
			var vm = new PatientView
			{
				Patient = patient,
				VisitSchedules = visitSchedules
			};
			return View(vm);
		}

		//It displays a calendar view for scheduling a new visit for a specific patient
		public IActionResult Calendar(int id)
		{
			var vm = new CalendarView
			{
				PatientId = id,
				Year = DateTime.Now.Year,
				Month = DateTime.Now.Month,
				Today = DateTime.Now
			};
			return View(vm);
		}

		//It Gets the visit details from the Details and populates the calendar view
		[HttpGet]
		public async Task<IActionResult> GetSchedule(int id)
		{
					var schedules = await _context.VisitSchedule
			.Where(vs => vs.PatientId == id && vs.IsDeleted)
			.Select(vs => new
			{
				id = vs.Id,
				title = $"{vs.status} Visit ({vs.Duration})",
				start = vs.ScheduledDate.ToString("yyyy-MM-ddTHH:mm:ss"),
				end = vs.ScheduledDate.AddHours(1).ToString("yyyy-MM-ddTHH:mm:ss"),
				color = vs.status == "Confirmed" ? "#198754" :
						vs.status == "InProgress" ? "#ffc107" :
						vs.status == "Completed" ? "#0d6efd" :
						vs.status == "Cancelled" ? "#dc3545" : "#6c757d",
				extendedProps = new
				{
					reason = vs.Reason,
					status = vs.status,
					duration = vs.Duration
				}
			})
			.ToListAsync(); 
			return Json(schedules);
		}
		//It Gets the create form 
		public async Task<IActionResult> Create(int id, DateTime? date)
		{
			var patient = await _context.Patients.FindAsync(id);
			if (patient == null)
				return NotFound();

			var viewModel = new VisitScheduleViewModel
			{
				PatientId = patient.Id,
				ScheduledDate = date ?? DateTime.Now
			};

			ViewBag.Patient = patient;
			return View(viewModel);
		}
		//The post method for create 

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(VisitScheduleViewModel vm)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user == null)
			{
				ModelState.AddModelError("", "You must be logged in.");
				return View(vm);
			}

			if (!ModelState.IsValid)
			{
				return View(vm);
			}

			var schedule = new VisitSchedule
			{
				PatientId = vm.PatientId,
				ScheduleType = vm.ScheduleType,
				ScheduledDate = vm.ScheduledDate,
				Reason = vm.Reason,
				Duration = vm.Duration,
				CancellationReason = vm.CancellationReason,
				DoctorId = user.Id,
				status = "Confirmed"
			};

			try
			{
				_context.VisitSchedule.Add(schedule);
				await _context.SaveChangesAsync();

				TempData["SuccessMessage"] = "Patient appointment successfully scheduled!";
				return RedirectToAction("Details", "VisitSchedule", new { id = vm.PatientId });
			}
			catch (DbUpdateConcurrencyException)
			{
				ModelState.AddModelError("", "Unable to save changes. Try again.");
			}

			ViewBag.Patient = await _context.Patients.FindAsync(vm.PatientId);
			return View(vm);
		}

		// GET: VisitSchedule/Edit/5
		[HttpGet]
		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null)
				return NotFound();

			var schedule = await _context.VisitSchedule
				.FirstOrDefaultAsync(e => e.Id == id);

			if (schedule == null)
				return NotFound();

			var vm = new VisitScheduleViewModel
			{
				Id = schedule.Id,
				PatientId = schedule.PatientId,
				ScheduledDate = schedule.ScheduledDate,
				Reason = schedule.Reason,
				Duration= schedule.Duration,
				status=schedule.status
			};

			return View(vm);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, VisitScheduleViewModel vm)
		{
			if (id != vm.Id)
				return NotFound();

			// Validate cancellation reason before checking ModelState
			if (vm.status == "Cancelled" && string.IsNullOrWhiteSpace(vm.CancellationReason))
			{
				ModelState.AddModelError("CancellationReason", "Please provide a reason for cancellation.");
			}

			if (ModelState.IsValid)
			{
				try
				{
					var schedule = await _context.VisitSchedule.FindAsync(id);
					if (schedule == null)
						return NotFound();

					// Update properties
					schedule.PatientId = vm.PatientId;
					schedule.ScheduleType = vm.ScheduleType;
					schedule.ScheduledDate = vm.ScheduledDate;
					schedule.Reason = vm.Reason;
					schedule.Duration = vm.Duration;
					schedule.status = vm.status;
					schedule.CancellationReason = vm.status == "Cancelled" ? vm.CancellationReason : null;

					_context.Update(schedule);
					await _context.SaveChangesAsync();

					TempData["SuccessMessage"] = "Schedule updated successfully!";
					return RedirectToAction("Details", "VisitSchedule", new { id = vm.PatientId });
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!_context.VisitSchedule.Any(e => e.Id == vm.Id))
						return NotFound();
					else
						throw;
				}
			}

			// If validation fails, return to view
			return View(vm);
		}

		//Get method for Delete
		public async Task<IActionResult> Delete(int id)
		{
			var schedule = await _context.VisitSchedule
				.Include(vs => vs.Patient)
				.FirstOrDefaultAsync(vs => vs.Id == id && vs.IsDeleted);
			if (schedule == null)
				return NotFound();

			//Map the entity to ViewModel
			var model = new VisitScheduleViewModel
			{
				Id = schedule.Id,
				PatientId = schedule.PatientId,
				ScheduleType = schedule.ScheduleType,
				ScheduledDate = schedule.ScheduledDate,
				Reason = schedule.Reason,
				Duration=schedule.Duration,
				status=schedule.status
				//IsCompleted = schedule.IsCompleted
			};
			return View(model);
		}

		//Post method for Delete
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var schedule = await _context.VisitSchedule.FindAsync(id);
			if (schedule != null)
			{
				//Soft delete
				schedule.IsDeleted = false;
				_context.Update(schedule);
				await _context.SaveChangesAsync();
				TempData["DeleteMessage"] = "Schedule deleted successfully!";
			}

			//Redirect to Details of the patient
			return RedirectToAction("Details", "VisitSchedule", new { id = schedule.PatientId });
		}

		public async Task<IActionResult> DownloadPdf(int id)
		{
			var visit = await _context.VisitSchedule
				.Include(v => v.Patient)
				.FirstOrDefaultAsync(v => v.Id == id);

			if (visit == null)
				return NotFound();

			using (var ms = new MemoryStream())
			{
				var doc = new Document(PageSize.A4, 50, 50, 80, 50);
				PdfWriter.GetInstance(doc, ms).CloseStream = false;
				doc.Open();

				// ====== HEADER ======
				var headerTable = new PdfPTable(2);
				headerTable.WidthPercentage = 100;
				float[] widths = { 70f, 30f };
				headerTable.SetWidths(widths);

				// Left cell - logo
				//string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "assets", "img", "Logos", "logo.png");
				string logoPath = Path.Combine(_env.WebRootPath, "assets", "img", "Logos", "transparentlogo.png");
				if (System.IO.File.Exists(logoPath))
				{
					var logo = iTextSharp.text.Image.GetInstance(logoPath);
					logo.ScaleToFit(120f, 80f);
					logo.Alignment = Element.ALIGN_CENTER;

					PdfPCell logoCell = new PdfPCell(logo)
					{
						Border = Rectangle.NO_BORDER,
						HorizontalAlignment = Element.ALIGN_CENTER
					};
					headerTable.AddCell(logoCell);
				}
				else
				{
					headerTable.AddCell(new PdfPCell(new Phrase("Hospital Logo")) { Border = Rectangle.NO_BORDER });
				}

				// Right cell - date
				var dateCell = new PdfPCell(new Phrase(
					DateTime.Now.ToString("dd MMM yyyy HH:mm"),
					FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL, new BaseColor(0, 0, 0))
				));
				dateCell.Border = Rectangle.NO_BORDER;
				dateCell.HorizontalAlignment = Element.ALIGN_RIGHT;
				dateCell.VerticalAlignment = Element.ALIGN_TOP;
				headerTable.AddCell(dateCell);

				doc.Add(headerTable);
				doc.Add(new Paragraph("\n"));

				// ====== TITLE ======
				var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(0, 0, 0));
				var title = new Paragraph("Appointment Schedule Report", titleFont);
				title.Alignment = Element.ALIGN_CENTER;
				doc.Add(title);
				doc.Add(new Paragraph("\n"));

				// ====== PATIENT INFO ======
				var infoTable = new PdfPTable(1);
				infoTable.WidthPercentage = 70;
				infoTable.HorizontalAlignment = Element.ALIGN_CENTER;

				var infoText = $"Name: {visit.Patient.FirstName} {visit.Patient.LastName}\n" +
							   $"Date of Birth: {visit.Patient.DateOfBirth:dd MMM yyyy}\n" +
							   $"Gender: {visit.Patient.Gender}\n" +
							   $"Contact: {visit.Patient.ContactNumber}";
							  

				var infoCell = new PdfPCell(new Phrase(infoText,
					FontFactory.GetFont(FontFactory.HELVETICA, 11, new BaseColor(0, 0, 0))))
				{
					Border = Rectangle.NO_BORDER,
					PaddingBottom = 10,
					HorizontalAlignment = Element.ALIGN_CENTER
				};
				infoTable.AddCell(infoCell);
				doc.Add(infoTable);
				doc.Add(new Paragraph("\n"));

				// ====== APPOINTMENT DETAILS TABLE ======
				var sectionTitle = new Paragraph("Appointment Details",
					FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13, new BaseColor(0, 0, 0)))
				{
					Alignment = Element.ALIGN_CENTER
				};
				doc.Add(sectionTitle);
				doc.Add(new Paragraph(" "));

				var table = new PdfPTable(4);
				table.WidthPercentage = 100;
				table.SetWidths(new float[] { 25, 25, 25, 25 });

				// Header styling
				BaseColor headerColor = new BaseColor(230, 230, 250); // light gray/lavender tone
				Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, new BaseColor(0, 0, 0));
				string[] headers = { "Appointment Date", "Time", "Reason", "Status" };

				foreach (var header in headers)
				{
					PdfPCell cell = new PdfPCell(new Phrase(header, headerFont))
					{
						BackgroundColor = headerColor,
						HorizontalAlignment = Element.ALIGN_CENTER,
						Padding = 5
					};
					table.AddCell(cell);
				}

				// Appointment data
				Font cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 0, 0));
				table.AddCell(new PdfPCell(new Phrase(visit.ScheduledDate.ToString("dd MMM yyyy"), cellFont)) { Padding = 5 });
				table.AddCell(new PdfPCell(new Phrase(visit.ScheduledDate.ToString("hh:mm tt"), cellFont)) { Padding = 5 });
				table.AddCell(new PdfPCell(new Phrase(visit.Reason ?? "N/A", cellFont)) { Padding = 5 });
				table.AddCell(new PdfPCell(new Phrase(visit.status ?? "N/A", cellFont)) { Padding = 5 });

				doc.Add(table);
				doc.Add(new Paragraph("\n\n"));

				// ====== FOOTER ======
				var footer = new Paragraph("Generated by Ward Management System",
					FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 9, new BaseColor(100, 100, 100)))
				{
					Alignment = Element.ALIGN_CENTER
				};
				doc.Add(footer);

				// Finalize document
				doc.Close();
				ms.Position = 0;

				return File(ms.ToArray(), "application/pdf", $"Appointment_{visit.Patient.FirstName}_{visit.Patient.LastName}.pdf");
			}
		}

	}
}
