using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.ViewModels;
using System.IO;
using System.Threading.Tasks;
using System.Linq;

namespace WebApplicationMVC.Models.Kananelo
{
	public class NurseInstructionController : Controller
	{
		private readonly AppDbContext _context;
		public readonly IWebHostEnvironment _env;

		public NurseInstructionController(AppDbContext context, IWebHostEnvironment env)
		{
			_context = context;
			_env = env;
		}
		//
		public async Task<IActionResult> Index()
		{
			var patients = await _context.Patients
				.Include(p => p.Ward)
				.Include(p => p.PatientVisits)
					.ThenInclude(v => v.PatientInstructions)
				.Where(p => p.IsActive &&
							p.PatientVisits.Any(v => v.PatientInstructions.Any()))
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

		public async Task<IActionResult> InstructionsView(int id)
		{
			var patient = await _context.Patients.FindAsync(id);
			var instructions = await _context.PatientInstruction
				.Include(i => i.Visit)
				.ThenInclude(v => v.Doctor)
				.Where(i => i.Visit.PatientId == id && i.IsDeleted)
				.ToListAsync();

			var vm = new NurseInstructionView
			{
				Patient = patient,
				Instructions = instructions
			};

			return View(vm);
		}

		[HttpPost]
		public async Task<IActionResult> MarkCompleted(int id)
		{
			var instruction = await _context.PatientInstruction
				.Include(i => i.Visit)
				.FirstOrDefaultAsync(i => i.Id == id);

			if (instruction == null) return NotFound();

			instruction.Status = "Completed";
			instruction.CompletedAt = DateTime.Now;
			await _context.SaveChangesAsync();

			return RedirectToAction("InstructionsView","NurseInstruction", new { id = instruction.Visit.PatientId });
		}

		// Re-enabled PDF download with async, null-safety and using MemoryStream properly
		//public async Task<IActionResult> DownloadPdf(int id)
		//{
		//	var patient = await _context.Patients
		//		.Include(p => p.Ward)
		//		.FirstOrDefaultAsync(p => p.Id == id);

		//	if (patient == null) return NotFound();

		//	var instructions = await _context.PatientInstruction
		//		.Include(i => i.Visit)
		//		.ThenInclude(v => v.Doctor)
		//		.Where(i => i.Visit.PatientId == id && i.Status == "Completed")
		//		.ToListAsync();

		//	using var ms = new MemoryStream();
		//	var doc = new Document();
		//	var writer = PdfWriter.GetInstance(doc, ms);
		//	writer.CloseStream = false;
		//	doc.Open();

		//	doc.Add(new Paragraph($"Instruction for : {patient.FirstName} {patient.LastName}"));
		//	doc.Add(new Paragraph($"Date of Birth: {patient.DateOfBirth.ToShortDateString() ?? string.Empty}"));
		//	doc.Add(new Paragraph($"Gender: {patient.Gender}"));
		//	doc.Add(new Paragraph($"Contact: {patient.ContactNumber}"));
		//	doc.Add(new Paragraph($"Ward: {patient.Ward?.Name ?? string.Empty}"));
		//	doc.Add(new Paragraph(" "));
		//	doc.Add(new Paragraph("Completed Instructions:"));
		//	doc.Add(new Paragraph(" "));

		//	var table = new PdfPTable(4) { WidthPercentage = 100 };
		//	table.AddCell("Visit Date");
		//	table.AddCell("Doctor");
		//	table.AddCell("Instruction");
		//	table.AddCell("Completed At");

		//	foreach (var i in instructions)
		//	{
		//		table.AddCell(i.Visit?.VisitDate.ToShortDateString() ?? string.Empty);
		//		table.AddCell(i.Visit?.Doctor?.FullName ?? string.Empty);
		//		table.AddCell(i.InstructionText ?? string.Empty);
		//		table.AddCell(i.CompletedAt?.ToString("dd MMM yyyy HH:mm") ?? string.Empty);
		//	}

		//	doc.Add(table);
		//	doc.Close();

		//	var bytes = ms.ToArray();
		//	return File(bytes, "application/pdf", $"Instructions_{patient.FirstName}_{patient.LastName}.pdf");
		//}
		//USE THIS ONE !!!

		public IActionResult DownloadPdf(int id)
		{
			var patient = _context.Patients
				.Include(p => p.Ward)
				.FirstOrDefault(p => p.Id == id);

			var instructions = _context.PatientInstruction
				.Include(i => i.Visit)
				.ThenInclude(v => v.Doctor)
				.Where(i => i.Visit.PatientId == id && i.Status == "Completed")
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

				// Left cell - logo (centered horizontally)
				//string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "img", "Logos", "transparentlogo.png");
				string logoPath = Path.Combine(_env.WebRootPath, "assets", "img", "Logos", "transparentlogo.png");
				if (System.IO.File.Exists(logoPath))
				{
					var logo = iTextSharp.text.Image.GetInstance(logoPath);
					logo.ScaleToFit(120f, 80f);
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

				// Right cell - date (aligned right)
				var dateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd MMM yyyy HH:mm"),
					FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL, new BaseColor(0, 0, 0))));
				dateCell.Border = Rectangle.NO_BORDER;
				dateCell.HorizontalAlignment = Element.ALIGN_RIGHT;
				dateCell.VerticalAlignment = Element.ALIGN_TOP;
				headerTable.AddCell(dateCell);

				doc.Add(headerTable);
				doc.Add(new Paragraph("\n"));

				// ====== TITLE ======
				var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(0, 0, 0));
				var title = new Paragraph("Patient Instruction Report", titleFont);
				title.Alignment = Element.ALIGN_CENTER;
				doc.Add(title);
				doc.Add(new Paragraph("\n"));

				// ====== PATIENT INFO ======
				var infoTable = new PdfPTable(1);
				infoTable.WidthPercentage = 70;
				infoTable.HorizontalAlignment = Element.ALIGN_CENTER;

				var infoText = $"Name: {patient.FirstName} {patient.LastName}\n" +
							   $"Date of Birth: {patient.DateOfBirth:dd MMM yyyy}\n" +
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

				// ====== COMPLETED INSTRUCTIONS TABLE ======
				var sectionTitle = new Paragraph("Completed Instructions", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13, new BaseColor(0, 0, 0)));
				sectionTitle.Alignment = Element.ALIGN_CENTER;
				doc.Add(sectionTitle);
				doc.Add(new Paragraph(" "));

				var table = new PdfPTable(4);
				table.WidthPercentage = 100;
				table.SetWidths(new float[] { 20, 25, 35, 20 });

				// Header styling
				BaseColor headerColor = new BaseColor(230, 230, 250);
				Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, new BaseColor(0, 0, 0));
				string[] headers = { "Visit Date", "Doctor", "Instruction", "Completed At" };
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

				Font cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 0, 0));
				foreach (var i in instructions)
				{
					table.AddCell(new PdfPCell(new Phrase(i.Visit.VisitDate.ToShortDateString(), cellFont)));
					table.AddCell(new PdfPCell(new Phrase(i.Visit.Doctor.FullName, cellFont)));
					table.AddCell(new PdfPCell(new Phrase(i.InstructionText, cellFont)));
					table.AddCell(new PdfPCell(new Phrase(i.CompletedAt?.ToString("dd MMM yyyy HH:mm"), cellFont)));
				}

				doc.Add(table);
				doc.Add(new Paragraph("\n\n"));

				// ====== FOOTER ======
				var footer = new Paragraph("Generated by Ward Management System", FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 9, new BaseColor(100, 100, 100)));
				footer.Alignment = Element.ALIGN_CENTER;
				doc.Add(footer);

				doc.Close();

				ms.Position = 0;
				return File(ms.ToArray(), "application/pdf", $"Instructions_{patient.FirstName}_{patient.LastName}.pdf");
			}
		}
	}
}
