using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Threading.Tasks;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
	public class PatientInstructionController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;
		public readonly IWebHostEnvironment _env;

		public PatientInstructionController(AppDbContext context, UserManager<ApplicationUser> userManager,IWebHostEnvironment env)
		{
			_context = context;
			_userManager = userManager;
			_env = env;
		}
		
		// This method is to view the instructions of a specific visit
		public async Task<IActionResult> Index(int id)
		{
			var visit = await _context.PatientVisit
				.Include(v => v.Patient)
				.FirstOrDefaultAsync(v => v.Id == id);

			if (visit == null) return NotFound();

			var instructions = await _context.PatientInstruction
				.Where(i => i.VisitId == id && i.IsDeleted)
				.ToListAsync();

			var vm = new PatientView
			{
				Patient = visit.Patient,
				Visits = new List<PatientVisit> { visit }, // FIX: wrap visit in a list
				PatientInstructions = instructions
			};

			return View(vm); // Create this view next
		}


		//Get method for Create
		public async Task<IActionResult> Create(int visitId)
		{
			var visit = await _context.PatientVisit.FindAsync(visitId);
			if (visit == null) return NotFound();

			var vm = new PatientInstructionCreateViewModel
			{
				VisitId = visitId
			};

			ViewBag.Visit = visit;
			return View(vm);
		}

		//Post method for Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(PatientInstructionCreateViewModel vm)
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

			if (vm.Category == "Other" && string.IsNullOrWhiteSpace(vm.OtherDetails))
			{
				ModelState.AddModelError("OtherDetails", "Please provide details for 'Other' category.");
				return View(vm);
			}

			var instruction = new PatientInstruction
			{
				VisitId = vm.VisitId,
				InstructionText = vm.InstructionText,
				Category = vm.Category,
				OtherDetails = vm.OtherDetails,
				CancellationReason = vm.CancellationReason,
				ValidUntil = vm.ValidUntil,
				CreatedAt = DateTime.Now,
				Status = "Active",
				DoctorId = user.Id
			};

			try
			{
				_context.PatientInstruction.Add(instruction);
				await _context.SaveChangesAsync();

				TempData["SuccessMessage"] = "Instruction created successfully!";
				return RedirectToAction("Index", "PatientInstruction", new { id = vm.VisitId });
			}
			catch (DbUpdateConcurrencyException)
			{
				ModelState.AddModelError("", "Unable to save changes. Try again.");
			}

			return View(vm);
		}

		//Get method for Edit
		[HttpGet]
		public async Task<IActionResult> Edit(int? id)
		{
			if(id == null) 
				return NotFound();
			var instruction = await _context.PatientInstruction.
				FirstOrDefaultAsync(x => x.Id == id);
			if(instruction == null)
				return NotFound();

			var model = new PatientInstructionViewModel
			{
				Id = instruction.Id,
				VisitId = instruction.VisitId,
				InstructionText = instruction.InstructionText,
				Category = instruction.Category,
				OtherDetails = instruction.OtherDetails,
				Status = instruction.Status,
				CancellationReason = instruction.CancellationReason,
				ValidUntil = instruction.ValidUntil,
				
			};
			return View(model);
		}
		//Post method for Edit
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, PatientInstructionViewModel model)
		{
			
			if (id != model.Id)
				return NotFound();

			// Validate OtherDetails if Status is "Other"
			if (model.Category == "Other" && string.IsNullOrWhiteSpace(model.OtherDetails))
			{
				ModelState.AddModelError("OtherDetails", "Please provide details for 'Other' status.");
			}
			//Validate CancellationReason if Status is "Cancelled"
			if (model.Status == "Cancelled" && string.IsNullOrWhiteSpace(model.CancellationReason))
			{
				ModelState.AddModelError("CancellationReason", "Please provide a reason for cancellation.");
			}

			if (ModelState.IsValid)
			{
				try
				{
					// Fetch the existing instruction
					var instruction = await _context.PatientInstruction.FindAsync(id);
					if (instruction == null)
						return NotFound();

					// Update fields
					instruction.InstructionText = model.InstructionText;
					instruction.Category = model.Category;
					instruction.OtherDetails = model.OtherDetails;
					instruction.Status = model.Status;
					instruction.CancellationReason = model.CancellationReason;
					instruction.ValidUntil = model.ValidUntil;

					_context.Update(instruction);
					await _context.SaveChangesAsync();

					TempData["SuccessMessage"] = "Instruction updated successfully!";
					return RedirectToAction("Index", "PatientInstruction", new { id = instruction.VisitId });
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!_context.PatientInstruction.Any(i=>i.Id==model.Id))
						return NotFound();
					else
						throw;
				}
			}
			// If we got this far, something failed; redisplay form
			return View(model);
		}
		//Get method for Delete
		public async Task<IActionResult>Delete(int id)
		{
			
			var instruction = await _context.PatientInstruction.
				FirstOrDefaultAsync(i => i.Id==id && i.IsDeleted);
			
			if (instruction == null) 
				return NotFound();

			return View(instruction);
		}
		//Post method for Delete
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var instruction = await _context.PatientInstruction
				.FindAsync(id);
			if (instruction != null)
			{
				// Soft delete by setting IsDeleted to false
				instruction.IsDeleted = false;
				_context.Update(instruction);
				await _context.SaveChangesAsync();
				TempData["DeleteMessage"] = "Instruction deleted successfully!";
				
			}
			return RedirectToAction("Index", "PatientInstruction", new { id = instruction.VisitId });
		}


		//This method enables PDF export of instructions
		public IActionResult DownloadPdf(int id)
		{
			var patient = _context.Patients
				.Include(p => p.Ward)
				.FirstOrDefault(p => p.Id == id);

			var instructions = _context.PatientInstruction
				.Include(i => i.Visit)
				.ThenInclude(v => v.Doctor)
				.Where(i => i.Visit.PatientId == id && i.Status == "Active")
				.ToList();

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

				string logoPath = Path.Combine(_env.WebRootPath, "assets", "img", "Logos", "transparentlogo.png");
				if (System.IO.File.Exists(logoPath))
				{
					var logo = iTextSharp.text.Image.GetInstance(logoPath);
					logo.ScaleToFit(120f, 80f);
					logo.Alignment = Element.ALIGN_CENTER;

					var logoCell = new PdfPCell(logo) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_CENTER };
					headerTable.AddCell(logoCell);
				}
				else
				{
					headerTable.AddCell(new PdfPCell(new Phrase("Hospital Logo")) { Border = Rectangle.NO_BORDER });
				}

				var dateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd MMM yyyy HH:mm"),
					FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL, new BaseColor(0, 0, 0))))
				{ Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, VerticalAlignment = Element.ALIGN_TOP };

				headerTable.AddCell(dateCell);
				doc.Add(headerTable);
				doc.Add(new Paragraph("\n"));

				// ====== TITLE ======
				var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(0, 0, 0));
				var title = new Paragraph("Patient Instruction Report", titleFont) { Alignment = Element.ALIGN_CENTER };
				doc.Add(title);
				doc.Add(new Paragraph("\n"));

				// ====== PATIENT INFO ======
				var infoTable = new PdfPTable(1) { WidthPercentage = 70, HorizontalAlignment = Element.ALIGN_CENTER };
				var infoText = $"Name: {patient.FirstName} {patient.LastName}\n" +
							   $"Date of Birth: {patient.DateOfBirth:dd MMM yyyy}\n" +
							   $"Gender: {patient.Gender}\n" +
							   $"Contact: {patient.ContactNumber}\n" +
							   $"Ward: {patient.Ward?.Name ?? "N/A"}";
				var infoCell = new PdfPCell(new Phrase(infoText, FontFactory.GetFont(FontFactory.HELVETICA, 11, new BaseColor(0, 0, 0))))
				{ Border = Rectangle.NO_BORDER, PaddingBottom = 10, HorizontalAlignment = Element.ALIGN_CENTER };
				infoTable.AddCell(infoCell);
				doc.Add(infoTable);
				doc.Add(new Paragraph("\n"));

				// ====== INSTRUCTIONS TABLE ======
				var sectionTitle = new Paragraph("Active Instructions", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13, new BaseColor(0, 0, 0)))
				{ Alignment = Element.ALIGN_CENTER };
				doc.Add(sectionTitle);
				doc.Add(new Paragraph(" "));

				// Table with Category and OtherDetails
				var table = new PdfPTable(6) { WidthPercentage = 100 };
				table.SetWidths(new float[] { 15, 20, 25, 15, 15, 10 }); // Adjust widths

				BaseColor headerColor = new BaseColor(230, 230, 250);
				Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, new BaseColor(0, 0, 0));
				string[] headers = { "Visit Date", "Doctor", "Instruction", "Category", "Other Details", "Created At" };

				foreach (var header in headers)
				{
					var cell = new PdfPCell(new Phrase(header, headerFont))
					{ BackgroundColor = headerColor, HorizontalAlignment = Element.ALIGN_CENTER, Padding = 5 };
					table.AddCell(cell);
				}

				Font cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 0, 0));
				foreach (var i in instructions)
				{
					table.AddCell(new PdfPCell(new Phrase(i.Visit.VisitDate.ToShortDateString(), cellFont)));
					table.AddCell(new PdfPCell(new Phrase(i.Visit.Doctor.FullName, cellFont)));
					table.AddCell(new PdfPCell(new Phrase(i.InstructionText, cellFont)));
					table.AddCell(new PdfPCell(new Phrase(i.Category ?? "-", cellFont)));
					table.AddCell(new PdfPCell(new Phrase(i.Category == "Other" ? i.OtherDetails ?? "-" : "-", cellFont)));
					table.AddCell(new PdfPCell(new Phrase(i.CreatedAt.ToString("dd MMM yyyy HH:mm"), cellFont)));
				}

				doc.Add(table);
				doc.Add(new Paragraph("\n\n"));

				// ====== FOOTER ======
				var footer = new Paragraph("Generated by Ward Management System", FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 9, new BaseColor(100, 100, 100)))
				{ Alignment = Element.ALIGN_CENTER };
				doc.Add(footer);

				doc.Close();

				ms.Position = 0;
				return File(ms.ToArray(), "application/pdf", $"Instructions_{patient.FirstName}_{patient.LastName}.pdf");
			}
		}



	}
}
