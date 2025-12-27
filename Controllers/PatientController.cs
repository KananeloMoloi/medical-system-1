using AspNetCoreGeneratedDocument;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class PatientController : Controller
    {
        private readonly AppDbContext _context;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public readonly IWebHostEnvironment _env;

        public PatientController(AppDbContext context, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
            _env = env;
        }

        // GET: Patient
        public async Task<IActionResult> Index(
    string sortOrder,
    string currentFilter,
    string searchString,
    string statusFilter)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParam"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateSortParam"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["StatusSortParam"] = sortOrder == "Status" ? "status_desc" : "Status";

            if (searchString == null)
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentStatusFilter"] = statusFilter;

            var patients = from p in _context.Patients
                           .Include(p => p.Doctor)
                           .Include(p => p.Ward)
                           .Include(p => p.Addresses)
                           select p;

            if (!String.IsNullOrEmpty(searchString))
            {
                patients = patients.Where(p =>
                    (p.FirstName + " " + p.LastName).Contains(searchString) ||
                    (p.Ward != null && p.Ward.Name.Contains(searchString))
                );
            }

            if (!String.IsNullOrEmpty(statusFilter))
            {
                if (statusFilter == "Active")
                {
                    patients = patients.Where(p => p.Status != "ReadyForDischarge" && p.IsActive == true);
                }
                else if (statusFilter == "Discharged")
                {
                    patients = patients.Where(p => p.Status != "ReadyForDischarge" && p.IsActive == false);
                }
                else if (statusFilter == "ReadyForDischarge")
                {
                    patients = patients.Where(p => p.Status == "ReadyForDischarge");
                }
            }

            switch (sortOrder)
            {
                case "name_desc":
                    patients = patients.OrderByDescending(p => p.LastName).ThenByDescending(p => p.FirstName);
                    break;
                case "Date":
                    patients = patients.OrderBy(p => p.AdmissionDate);
                    break;
                case "date_desc":
                    patients = patients.OrderByDescending(p => p.AdmissionDate);
                    break;
                case "Status":
                    patients = patients.OrderBy(p => p.Status == "ReadyForDischarge" ? 1 : (p.IsActive ? 2 : 3));
                    break;
                case "status_desc":
                    patients = patients.OrderByDescending(p => p.Status == "ReadyForDischarge" ? 1 : (p.IsActive ? 2 : 3));
                    break;
                default:
                    patients = patients.OrderBy(p => p.LastName).ThenBy(p => p.FirstName);
                    break;
            }

            ViewBag.ActivePatientsCount = await _context.Patients.CountAsync(p => p.IsActive);
            ViewBag.ReadyForDischargeCount = await _context.Patients.CountAsync(p => p.Status == "ReadyForDischarge");

            return View(await patients.AsNoTracking().ToListAsync());
        }

        // GET: Patient/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .Include(p => p.Addresses)
                .Include(p => p.PatientMovements)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();
            return View(patient);
        }

        // GET: Patient/Create
        public async Task<IActionResult> Create()
        {
            Patient? patient = null;

            // Safely read TempData flag (avoid unboxing warnings)
            if (TempData.TryGetValue("ReactivatePatientId", out var reactivateObj) && reactivateObj is int reactivateId)
            {
                patient = await _context.Patients
                    .Include(p => p.Addresses)
                    .Include(p => p.medicalHistories)
                    .FirstOrDefaultAsync(p => p.Id == reactivateId);

                if (patient != null)
                {
                    // Prepare object for re-admission flow (we don't persist yet)
                    patient.IsActive = true;
                    patient.Status = "Admitted";
                    patient.DischargeDate = null;
                }
            }

            // Ensure Addresses list exists for binding
            if (patient?.Addresses == null || !patient.Addresses.Any())
            {
                patient ??= new Patient(); // create new if null
                patient.Addresses = new List<Address> { new Address() };
            }

            // Dropdowns
            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", (Guid?)patient.DoctorId);
            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name", (int?)patient.WardId);
            ViewBag.Beds = _context.Beds
                .Where(b => !b.IsOccupied)
                .Include(b => b.Ward)
                .ToList();

            return View(patient);
        }

        // POST: Patient/Create
        // POST: Patient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient, int? BedId)
        {
            if (patient == null)
                return BadRequest("Patient data is required.");

            // Ensure required selections (ward/doctor) supplied
            if (patient.WardId == 0)
                ModelState.AddModelError("WardId", "Please select a ward for this patient.");

            if (patient.DoctorId == Guid.Empty)
                ModelState.AddModelError("DoctorId", "Please assign a doctor before admitting the patient.");

            // Remove validation keys for nested objects that we'll set programmatically
            // Patient navigation properties
            ModelState.Remove("Patient.medicalHistories");
            ModelState.Remove("Patient.MedicalHistory");
            ModelState.Remove("Patient.Doctor");
            ModelState.Remove("Patient.Ward");
            ModelState.Remove("Patient.Addresses");
            ModelState.Remove("Patient.PatientVisits");
            ModelState.Remove("Patient.Prescriptions");
            ModelState.Remove("Patient.DischargeInstructions");
            ModelState.Remove("Patient.VisitSchedules");
            ModelState.Remove("Patient.TreatPatients");
            ModelState.Remove("Patient.PatientVitals");
            ModelState.Remove("Patient.AdministerMedications");
            ModelState.Remove("Patient.MedicationTimes");
            ModelState.Remove("Patient.MedicineSchedules");
            ModelState.Remove("Patient.DoctorNotifications");
            ModelState.Remove("Patient.PatientMovements");
            ModelState.Remove("Patient.Status");
            ModelState.Remove("Status");

            // Remove Ward navigation property validation
            ModelState.Remove("Ward");
            ModelState.Remove("Ward.Name");
            ModelState.Remove("Ward.Beds");
            ModelState.Remove("Ward.Patients");
            ModelState.Remove("Ward.WardId");

            // Medical History fields - both casing variations
            ModelState.Remove("medicalHistory.Id");
            ModelState.Remove("medicalHistory.HistoryId");
            ModelState.Remove("medicalHistory.PatientId");
            ModelState.Remove("medicalHistory.Patient");
            ModelState.Remove("medicalHistory.CreatedOn");
            ModelState.Remove("MedicalHistory.Id");
            ModelState.Remove("MedicalHistory.HistoryId");
            ModelState.Remove("MedicalHistory.PatientId");
            ModelState.Remove("MedicalHistory.Patient");
            ModelState.Remove("MedicalHistory.CreatedOn");

            // Address fields - remove all validation since we handle them manually
            if (patient.Addresses != null)
            {
                foreach (var addr in patient.Addresses)
                {
                    var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    addr.UserId = Guid.TryParse(userIdStr, out var guid) ? guid : Guid.Empty;
                }

                for (int i = 0; i < patient.Addresses.Count; i++)
                {
                    ModelState.Remove($"Addresses[{i}].Id");
                    ModelState.Remove($"Addresses[{i}].PatientdId");  // Keep the typo as per database
                    ModelState.Remove($"Addresses[{i}].UserId");
                    ModelState.Remove($"Addresses[{i}].Patient");
                    ModelState.Remove($"Addresses[{i}].User");
                    ModelState.Remove($"Addresses[{i}].CreatedOn");
                    ModelState.Remove($"Addresses[{i}].ModifiedOn");
                    ModelState.Remove($"Addresses[{i}].IsActive");
                }
            }

            if (!ModelState.IsValid)
            {
                // Log validation errors for debugging
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key].Errors;
                    foreach (var error in errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"Validation Error [{key}]: {error.ErrorMessage}");
                    }
                }

                var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
                ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", patient?.DoctorId ?? Guid.Empty);
                ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name", patient?.WardId ?? 0);
                ViewBag.Beds = _context.Beds.Where(b => !b.IsOccupied).Include(b => b.Ward).ToList();
                return View(patient ?? new Patient());
            }

            Patient? existingPatient = null;

            // Reactivation logic - safely read TempData
            if (TempData.TryGetValue("ReactivatePatientId", out var tmp) && tmp is int reactivateId)
            {
                existingPatient = await _context.Patients
                    .Include(p => p.Addresses)
                    .Include(p => p.medicalHistories)
                    .FirstOrDefaultAsync(p => p.Id == reactivateId);

                // Clear the temp flag so it doesn't persist across requests unexpectedly
                TempData.Remove("ReactivatePatientId");
            }

            if (existingPatient != null)
            {
                // Update existing patient for re-admission
                existingPatient.FirstName = patient.FirstName;
                existingPatient.LastName = patient.LastName;
                existingPatient.DateOfBirth = patient.DateOfBirth;
                existingPatient.Gender = patient.Gender;
                existingPatient.Email = patient.Email;
                existingPatient.ContactNumber = patient.ContactNumber;
                existingPatient.DoctorId = patient.DoctorId;
                existingPatient.WardId = patient.WardId;
                existingPatient.IsActive = true;
                existingPatient.Status = "Admitted";
                existingPatient.DischargeDate = null;
                existingPatient.AdmissionDate = DateTime.Now;

                // add address if present (EF will set foreign key)
                if (patient.Addresses != null && patient.Addresses.Any())
                {
                    existingPatient.Addresses ??= new List<Address>();
                    foreach (var addr in patient.Addresses)
                    {
                        existingPatient.Addresses.Add(addr);
                    }
                }

                // Handle medical history from form manually
                var medicalHistory = ExtractMedicalHistoryFromForm();
                if (medicalHistory != null)
                {
                    medicalHistory.PatientId = existingPatient.Id;  // Use PatientId instead of HistoryId
                    medicalHistory.CreatedOn = DateTime.Now;
                    _context.MedicalHistory.Add(medicalHistory);
                }

                _context.Update(existingPatient);
                await _context.SaveChangesAsync();
            }
            else
            {
                // New patient admission
                patient.IsActive = true;
                patient.Status = "Admitted";
                patient.AdmissionDate = DateTime.Now;

                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                // Handle medical history from form manually
                var medicalHistory = ExtractMedicalHistoryFromForm();
                if (medicalHistory != null)
                {
                    medicalHistory.PatientId = patient.Id;  // Use PatientId instead of HistoryId
                    medicalHistory.CreatedOn = DateTime.Now;
                    _context.MedicalHistory.Add(medicalHistory);
                    await _context.SaveChangesAsync();
                }

                existingPatient = patient;
            }

            // Bed assignment + movement record
            if (BedId.HasValue && existingPatient != null)
            {
                var bed = await _context.Beds.FindAsync(BedId.Value);
                if (bed != null && !bed.IsOccupied)
                {
                    bed.IsOccupied = true;
                    bed.PatientId = existingPatient.Id;
                    _context.Update(bed);

                    var ward = await _context.Ward.FindAsync(existingPatient.WardId);

                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                    var movement = new PatientMovement
                    {
                        PatientId = existingPatient.Id,
                        FromLocation = "Admission",
                        ToLocation = ward?.Name ?? $"Ward {existingPatient.WardId}",
                        ToWardId = existingPatient.WardId,
                        ToBedId = BedId.Value,
                        MovedAt = existingPatient.AdmissionDate,
                        Type = MovementType.Admission,
                        MovedById = !string.IsNullOrEmpty(userId) && Guid.TryParse(userId, out var guid) ? guid : (Guid?)null
                    };

                    _context.PatientMovement.Add(movement);
                    await _context.SaveChangesAsync();
                }
            }

            TempData["SuccessMessage"] = "Patient admitted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Helper method to extract medical history from form
        private MedicalHistory? ExtractMedicalHistoryFromForm()
        {
            if (!Request.Form.ContainsKey("MedicalHistory.HasAllergies"))
                return null;

            return new MedicalHistory
            {
                // Don't set HistoryId - it's auto-generated
                // Don't set PatientId here - we'll set it before adding to context
                HasAllergies = Request.Form["MedicalHistory.HasAllergies"].ToString() == "true",
                AllergyDetails = Request.Form["MedicalHistory.AllergyDetails"].ToString(),
                HasChronicIllness = Request.Form["MedicalHistory.HasChronicIllness"].ToString() == "true",
                ChronicIllnessDetails = Request.Form["MedicalHistory.ChronicIllnessDetails"].ToString(),
                IsPregnant = Request.Form["MedicalHistory.IsPregnant"].ToString() == "true",
                UsesContraceptives = Request.Form["MedicalHistory.UsesContraceptives"].ToString() == "true",
                Smokes = Request.Form["MedicalHistory.Smokes"].ToString() == "true",
                DrinksAlcohol = Request.Form["MedicalHistory.DrinksAlcohol"].ToString() == "true",
                FamilyHeartDisease = Request.Form["MedicalHistory.FamilyHeartDisease"].Contains("true"),
                FamilyDiabetes = Request.Form["MedicalHistory.FamilyDiabetes"].Contains("true"),
                FamilyCancer = Request.Form["MedicalHistory.FamilyCancer"].Contains("true"),
                OtherNotes = Request.Form["MedicalHistory.OtherNotes"].ToString(),
                CreatedOn = DateTime.Now
            };
        }

        // GET: Patient/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null) return NotFound();

            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", patient.DoctorId);
            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name", patient.WardId);
            return View(patient);
        }

        // POST: Patient/Edit/5
        // POST: Patient/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.Id) return NotFound();

            // Remove validation for navigation properties
            ModelState.Remove("Doctor");
            ModelState.Remove("Ward");
            ModelState.Remove("Addresses");
            ModelState.Remove("PatientVisits");
            ModelState.Remove("Prescriptions");
            ModelState.Remove("DischargeInstructions");
            ModelState.Remove("medicalHistories");
            ModelState.Remove("VisitSchedules");
            ModelState.Remove("TreatPatients");
            ModelState.Remove("PatientVitals");
            ModelState.Remove("AdministerMedications");
            ModelState.Remove("MedicationTimes");
            ModelState.Remove("MedicineSchedules");
            ModelState.Remove("DoctorNotifications");
            ModelState.Remove("PatientMovements");

            if (ModelState.IsValid)
            {
                try
                {
                    var existingPatient = await _context.Patients
                        .FirstOrDefaultAsync(p => p.Id == id);

                    if (existingPatient == null)
                        return NotFound();

                    // Create transfer movement if ward changed
                    if (existingPatient.WardId != patient.WardId)
                    {
                        var oldWard = await _context.Ward.FindAsync(existingPatient.WardId);
                        var newWard = await _context.Ward.FindAsync(patient.WardId);

                        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                        var transferMovement = new PatientMovement
                        {
                            PatientId = existingPatient.Id,
                            FromLocation = oldWard?.Name ?? "Unknown Ward",
                            ToLocation = newWard?.Name ?? "Unknown Ward",
                            FromWardId = existingPatient.WardId,
                            ToWardId = patient.WardId,
                            MovedAt = DateTime.Now,
                            Type = MovementType.Transfer,
                            Notes = "Ward changed via edit",
                            MovedById = !string.IsNullOrEmpty(userId) && Guid.TryParse(userId, out var guid) ? guid : (Guid?)null
                        };

                        _context.PatientMovement.Add(transferMovement);
                    }

                    // Update ALL editable patient fields
                    existingPatient.FirstName = patient.FirstName;
                    existingPatient.LastName = patient.LastName;
                    existingPatient.DateOfBirth = patient.DateOfBirth;
                    existingPatient.Gender = patient.Gender;
                    existingPatient.Email = patient.Email;
                    existingPatient.ContactNumber = patient.ContactNumber;
                    existingPatient.DoctorId = patient.DoctorId;
                    existingPatient.WardId = patient.WardId;
                    existingPatient.IsTakingMedication = patient.IsTakingMedication;
                    existingPatient.MedicationName = patient.MedicationName;

                    // Mark as modified
                    _context.Entry(existingPatient).State = EntityState.Modified;
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Patient updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Patients.Any(e => e.Id == id))
                        return NotFound();
                    else
                        throw;
                }
            }

            // If ModelState is invalid, log errors for debugging
            foreach (var key in ModelState.Keys)
            {
                var errors = ModelState[key].Errors;
                foreach (var error in errors)
                {
                    System.Diagnostics.Debug.WriteLine($"Edit Validation Error [{key}]: {error.ErrorMessage}");
                }
            }

            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", patient.DoctorId);
            ViewBag.Wards = new SelectList(_context.Ward, "WardId", "Name", patient.WardId);
            return View(patient);
        }

        // GET: Patient/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var patient = await _context.Patients
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();

            return View(patient);
        }

        // POST: Patient/Delete/5 (Hard Delete)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                var bed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patient.Id);
                if (bed != null)
                {
                    bed.IsOccupied = false;
                    bed.PatientId = null;
                    _context.Update(bed);
                }

                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Patient/SoftDelete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient != null)
            {
                var dischargeMovement = new PatientMovement
                {
                    PatientId = patient.Id,
                    FromLocation = patient.Ward?.Name ?? "Unknown Ward",
                    ToLocation = "Discharged",
                    FromWardId = patient.WardId,
                    MovedAt = DateTime.Now,
                    Type = MovementType.Discharge,
                    Notes = "Patient discharged"
                };

                _context.PatientMovement.Add(dischargeMovement);

                patient.IsActive = false;
                patient.Status = "Discharged";
                patient.DischargeDate = DateTime.Now;
                _context.Update(patient);

                var bed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patient.Id);
                if (bed != null)
                {
                    bed.IsOccupied = false;
                    bed.PatientId = null;
                    _context.Update(bed);
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Reactivate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Addresses)
                .Include(p => p.medicalHistories)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();

            // Free current bed if any
            var currentBed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patient.Id);
            if (currentBed != null)
            {
                currentBed.PatientId = null;
                currentBed.IsOccupied = false;
                _context.Update(currentBed);
                await _context.SaveChangesAsync();
            }

            // mark reactivate flag and redirect to Create where the re-admit form will be pre-populated
            TempData["ReactivatePatientId"] = patient.Id;
            return RedirectToAction("Create");
        }

        // GET: Search
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return RedirectToAction(nameof(Index));

            var results = await _context.Patients
                .Where(p => p.IsActive &&
                            (p.FirstName + " " + p.LastName).Contains(query))
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .ToListAsync();

            return View("Index", results);
        }

        // GET: RecycleBin
        public async Task<IActionResult> RecycleBin(string period = "day")
        {
            var dischargedPatients = await _context.Patients
                .Where(p => !p.IsActive)
                .Include(p => p.Ward)
                .ToListAsync();

            var today = DateTime.Today;

            if (period == "day")
            {
                dischargedPatients = dischargedPatients
                    .Where(p => p.DischargeDate.HasValue && p.DischargeDate.Value.Date == today)
                    .ToList();
            }
            else if (period == "week")
            {
                var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                dischargedPatients = dischargedPatients
                    .Where(p => p.DischargeDate.HasValue && p.DischargeDate.Value.Date >= startOfWeek)
                    .ToList();
            }
            else if (period == "month")
            {
                dischargedPatients = dischargedPatients
                    .Where(p => p.DischargeDate.HasValue &&
                                p.DischargeDate.Value.Month == today.Month &&
                                p.DischargeDate.Value.Year == today.Year)
                    .ToList();
            }

            var totalToday = dischargedPatients.Count;
            var stays = dischargedPatients
                .Where(p => p.DischargeDate.HasValue)
                .Select(p => (p.DischargeDate.Value - p.AdmissionDate).TotalDays);

            double avgStay = stays.Any() ? Math.Round(stays.Average(), 1) : 0;

            ViewBag.TotalToday = totalToday;
            ViewBag.AvgStay = avgStay;
            ViewBag.Period = period;

            return View(dischargedPatients);
        }

        // GET: Ward Status for a patient
        public async Task<IActionResult> WardStatus(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .Include(p => p.PatientMovements.OrderByDescending(m => m.MovedAt))
                    .ThenInclude(m => m.ToWard)
                .Include(p => p.PatientMovements)
                    .ThenInclude(m => m.FromWard)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();

            ViewBag.Ward = await _context.Ward.ToListAsync();

            return View(patient);
        }

        // POST: Quick ward transfer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TransferToWard(int patientId, int ToLocationId, int? toBedId, string notes = "")
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null) return NotFound();

            var toWard = await _context.Ward.FindAsync(ToLocationId);

            var movement = new PatientMovement
            {
                PatientId = patientId,
                FromLocation = patient.Ward?.Name ?? "Unknown",
                ToLocation = toWard?.Name ?? "Unknown Ward",
                FromWardId = patient.WardId,
                ToWardId = ToLocationId,
                ToBedId = toBedId,
                MovedAt = DateTime.Now,
                Type = MovementType.Transfer,
                Notes = notes
            };

            if (toBedId.HasValue)
            {
                var currentBed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patientId);
                if (currentBed != null)
                {
                    currentBed.IsOccupied = false;
                    currentBed.PatientId = null;
                    _context.Update(currentBed);
                }

                var newBed = await _context.Beds.FindAsync(toBedId);
                if (newBed != null)
                {
                    newBed.IsOccupied = true;
                    newBed.PatientId = patientId;
                    _context.Update(newBed);
                }
            }

            patient.WardId = ToLocationId;
            _context.PatientMovement.Add(movement);
            _context.Update(patient);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(WardStatus), new { id = patientId });
        }

        // GET: Patient/ReviewDischarge/5
        public async Task<IActionResult> ReviewDischarge(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .Include(p => p.DischargeInstructions)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                return NotFound();

            return View(patient);
        }

        public async Task<IActionResult> DischargeQueue()
        {
            var patients = await _context.Patients
                .Where(p => p.Status == "ReadyForDischarge" && p.IsActive)
                .Include(p => p.Doctor)
                .Include(p => p.Ward)
                .ToListAsync();

            return View(patients);
        }

        // POST: Discharge patient (final check-out)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DischargePatient(int patientId, string notes = "")
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .Include(p => p.DischargeInstructions)
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null) return NotFound();

            var instructions = patient.DischargeInstructions;
            if (instructions == null || !instructions.Any())
            {
                ModelState.AddModelError("", "Discharge instructions are required before discharge.");
                return RedirectToAction(nameof(ReviewDischarge), new { id = patientId });
            }

            foreach (var di in instructions)
            {
                di.IsReviewedByAdmin = true;
                di.IsFinalized = true;
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var movement = new PatientMovement
            {
                PatientId = patientId,
                FromLocation = patient.Ward?.Name ?? "Unknown Ward",
                ToLocation = "Discharged",
                FromWardId = patient.WardId,
                MovedAt = DateTime.Now,
                Type = MovementType.Discharge,
                Notes = notes,
                MovedById = Guid.TryParse(userId, out var guid) ? guid : Guid.Empty
            };

            var bed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patientId);
            if (bed != null)
            {
                bed.IsOccupied = false;
                bed.PatientId = null;
                _context.Update(bed);
            }

            patient.IsActive = false;
            patient.Status = "Discharged";
            patient.DischargeDate = DateTime.Now;

            _context.PatientMovement.Add(movement);
            _context.Update(patient);

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Patient successfully discharged.";
            return RedirectToAction("ReviewDischarge", "Patient", new { id = patientId });
        }

        // Download PDF report for discharged patients
        public IActionResult DownloadDischargeReport(int id)
        {
            var patient = _context.Patients
                .Include(p => p.Ward)
                .FirstOrDefault(p => p.Id == id);

            var dischargeInstructions = _context.DischargeInstruction
                .Where(d => d.PatientId == id)
                .ToList();

            using (var ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4, 50, 50, 80, 50);
                PdfWriter.GetInstance(doc, ms).CloseStream = false;
                doc.Open();

                var headerTable = new PdfPTable(2) { WidthPercentage = 100 };
                headerTable.SetWidths(new float[] { 70f, 30f });

                string logoPath = Path.Combine(_env.WebRootPath, "assets", "img", "Logos", "transparentlogo.png");
                if (System.IO.File.Exists(logoPath))
                {
                    var logo = iTextSharp.text.Image.GetInstance(logoPath);
                    logo.ScaleToFit(100f, 60f);
                    var logoCell = new PdfPCell(logo)
                    {
                        Border = Rectangle.NO_BORDER,
                        HorizontalAlignment = Element.ALIGN_LEFT
                    };
                    headerTable.AddCell(logoCell);
                }
                else
                {
                    headerTable.AddCell(new PdfPCell(new Phrase("Hospital Logo")) { Border = Rectangle.NO_BORDER });
                }

                var dateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd MMM yyyy HH:mm"),
                    FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL, new BaseColor(0, 0, 0))))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    VerticalAlignment = Element.ALIGN_TOP
                };
                headerTable.AddCell(dateCell);
                doc.Add(headerTable);
                doc.Add(new Paragraph("\n"));

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(0, 0, 0));
                var title = new Paragraph("Discharge Instruction Report", titleFont)
                {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(title);
                doc.Add(new Paragraph("\n"));

                var infoTable = new PdfPTable(1)
                {
                    WidthPercentage = 90,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                string infoText = $"Name: {patient.FirstName} {patient.LastName}\n" +
                                  $"Gender: {patient.Gender}\n" +
                                  $"Admission Date: {patient.AdmissionDate:dd MMM yyyy}\n" +
                                  $"Ward: {patient.Ward?.Name ?? "N/A"}\n" +
                                  $"Status: {patient.Status}";

                var infoCell = new PdfPCell(new Phrase(infoText,
                    FontFactory.GetFont(FontFactory.HELVETICA, 11, new BaseColor(0, 0, 0))))
                {
                    Border = Rectangle.BOX,
                    BorderColor = new BaseColor(139, 21, 56),
                    Padding = 10,
                    BackgroundColor = new BaseColor(248, 249, 250)
                };
                infoTable.AddCell(infoCell);
                doc.Add(infoTable);
                doc.Add(new Paragraph("\n"));

                var sectionHeaderTable = new PdfPTable(1) { WidthPercentage = 100 };
                var headerCell = new PdfPCell(new Phrase("Discharge Instructions",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13, new BaseColor(0, 0, 0))))
                {
                    BackgroundColor = new BaseColor(139, 21, 56),
                    Padding = 8,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER
                };
                sectionHeaderTable.AddCell(headerCell);
                doc.Add(sectionHeaderTable);
                doc.Add(new Paragraph(" "));

                var table = new PdfPTable(4) { WidthPercentage = 100 };
                table.SetWidths(new float[] { 40, 25, 20, 15 });

                string[] headers = { "Instructions", "Diagnosis", "Discharge Date", "Follow-Up" };
                foreach (var h in headers)
                {
                    var cell = new PdfPCell(new Phrase(h,
                        FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, new BaseColor(0, 0, 0))))
                    {
                        BackgroundColor = new BaseColor(245, 245, 245),
                        Padding = 6,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    table.AddCell(cell);
                }

                Font rowFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 0, 0));
                foreach (var di in dischargeInstructions)
                {
                    table.AddCell(new PdfPCell(new Phrase(di.Instructions ?? "—", rowFont)) { Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase(di.DiagnosisSummary ?? "—", rowFont)) { Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase(di.DischargeDate?.ToString("dd MMM yyyy") ?? "—", rowFont)) { Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase(di.FollowUpDate?.ToString("dd MMM yyyy") ?? "—", rowFont)) { Padding = 5 });
                }

                doc.Add(table);
                doc.Add(new Paragraph("\n\n"));

                var scriptTitle = new Paragraph("Report Script", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, new BaseColor(139, 21, 56)))
                {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(scriptTitle);
                doc.Add(new Paragraph("This report summarizes the discharge instructions, diagnosis, and follow-up plan provided to the patient upon discharge.",
                    FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(0, 0, 0)))
                {
                    Alignment = Element.ALIGN_CENTER
                });
                doc.Add(new Paragraph("\n"));

                var footer = new Paragraph("Generated by Ward Management System", FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 9, new BaseColor(100, 100, 100)))
                {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(footer);

                doc.Close();
                ms.Position = 0;
                return File(ms.ToArray(), "application/pdf", $"DischargeReport_{patient.FirstName}_{patient.LastName}.pdf");
            }
        }
    }
}