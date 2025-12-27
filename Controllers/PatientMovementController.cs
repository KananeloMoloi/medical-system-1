using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class PatientMovementController : Controller
    {
        private readonly AppDbContext _context;

        public PatientMovementController(AppDbContext context)
        {
            _context = context;
        }

        // -------------------- LIST --------------------
        public async Task<IActionResult> Index()
        {
            var movements = _context.PatientMovement
                                    .Include(p => p.Patient)
                                    .OrderByDescending(p => p.MovedAt);
            return View(await movements.ToListAsync());
        }

        // -------------------- DETAILS -----------------
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movement = await _context.PatientMovement
                .Include(p => p.Patient)
                .FirstOrDefaultAsync(m => m.PatientMovementId == id);

            return movement == null ? NotFound() : View(movement);
        }

        // -------------------- CREATE (GET) ------------
        public IActionResult Create(int? patientId)
        {
            var patients = _context.Patients
                .Where(p => p.IsActive)
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName })
                .ToList();
            ViewData["PatientId"] = new SelectList(patients, "Id", "FullName", patientId);

            var wardLocations = _context.Ward.Select(w => w.Name).ToList();
            var tempLocations = new List<string>
            {
                "X-Ray",
                "Physiotherapy",
                "Radiology",
                "Operating Theatre",
                "Discharged",
                "Emergency"
            };

            ViewBag.Locations = new SelectList(wardLocations.Concat(tempLocations).Distinct());

            ViewBag.Wards = _context.Ward
                .Select(w => new { w.WardId, w.Name })
                .ToList();

            return View();
        }
        // -------------------- CREATE (POST) -----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("PatientId,FromLocation,ToLocation,MovedAt,ToWardId,ToBedId")] PatientMovement patientMovement)
        {
            // We removed PatientMovementId from Bind - it should be generated
            ModelState.Remove("Patient");

            // --- 1. VALIDATE FOREIGN KEYS ---
            // Check if the selected Patient actually exists
            var patient = await _context.Patients
                                .Include(p => p.Ward) // Include ward to get FromWardId
                                .FirstOrDefaultAsync(p => p.Id == patientMovement.PatientId);

            if (patient == null)
            {
                ModelState.AddModelError("PatientId", "The selected patient could not be found.");
            }
            else
            {
                // --- SET MISSING REQUIRED DATA ---
                // The object was missing the "FromWardId"
                patientMovement.FromWardId = patient.WardId;
            }

            // --- 2. CUSTOM VALIDATION ---
            if (patientMovement.ToWardId.HasValue && !patientMovement.ToBedId.HasValue)
            {
                ModelState.AddModelError("ToBedId", "Please select a bed when moving to a ward.");
            }
            if (patientMovement.MovedAt > DateTime.Now)
            {
                ModelState.AddModelError("MovedAt", "Movement date cannot be in the future.");
            }
            if (patientMovement.FromLocation == patientMovement.ToLocation)
            {
                ModelState.AddModelError("ToLocation", "From Location and To Location cannot be the same.");
            }

            // Check for bed occupation
            if (patientMovement.ToBedId.HasValue)
            {
                var bed = await _context.Beds.FindAsync(patientMovement.ToBedId.Value);
                if (bed != null && bed.IsOccupied && bed.PatientId != patientMovement.PatientId)
                {
                    ModelState.AddModelError("ToBedId", "Selected bed is already occupied.");
                }
            }

            // --- 3. SAVE CHANGES ---
            if (ModelState.IsValid)
            {
                // This logic only runs if it's a true ward/bed transfer
                if (patientMovement.ToWardId.HasValue && patientMovement.ToBedId.HasValue)
                {
                    // Free up the patient's current bed (if they have one)
                    var currentBed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == patientMovement.PatientId);
                    if (currentBed != null)
                    {
                        currentBed.IsOccupied = false;
                        currentBed.PatientId = null;
                        _context.Update(currentBed);
                    }

                    // Occupy the new bed
                    var newBed = await _context.Beds.FindAsync(patientMovement.ToBedId.Value);
                    if (newBed != null)
                    {
                        newBed.IsOccupied = true;
                        newBed.PatientId = patientMovement.PatientId;
                        _context.Update(newBed);

                        // Update the patient's main WardId
                        // (We already know 'patient' is not null from the validation above)
                        patient.WardId = patientMovement.ToWardId.Value;
                        _context.Update(patient);
                    }
                }

                // Set the movement type based on whether it was a ward transfer or temporary
                patientMovement.Type = (patientMovement.ToWardId.HasValue)
                                        ? MovementType.Transfer
                                        : MovementType.Temporary;

                // Add the new movement log
                _context.PatientMovement.Add(patientMovement);

                // Save all changes (patient, beds, and new movement) in one transaction
                await _context.SaveChangesAsync(); // This should now work

                TempData["SuccessMessage"] = "Patient movement successfully logged.";
                return RedirectToAction(nameof(Index));
            }

            // If we get here, something failed. Repopulate dropdowns.
            LoadDropDowns(patientMovement.PatientId, patientMovement.ToWardId, patientMovement.ToBedId);
            return View(patientMovement);
        }

        // -------------------- EDIT (POST) -------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("PatientMovementId,PatientId,FromLocation,ToLocation,MovedAt,ToWardId,ToBedId")]
            PatientMovement movement)
        {
            if (id != movement.PatientMovementId) return NotFound();
            ModelState.Remove("Patient");

            if (movement.ToWardId.HasValue && !movement.ToBedId.HasValue)
            {
                ModelState.AddModelError("ToBedId", "Please select a bed for the chosen ward.");
            }
            if (movement.MovedAt > DateTime.Now)
            {
                ModelState.AddModelError("MovedAt", "Movement date cannot be in the future.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (movement.ToWardId.HasValue && movement.ToBedId.HasValue)
                    {
                        var currentBed = await _context.Beds.FirstOrDefaultAsync(b => b.PatientId == movement.PatientId);
                        if (currentBed != null)
                        {
                            currentBed.IsOccupied = false;
                            currentBed.PatientId = null;
                        }

                        var newBed = await _context.Beds.FindAsync(movement.ToBedId);
                        if (newBed != null)
                        {
                            newBed.IsOccupied = true;
                            newBed.PatientId = movement.PatientId;
                        }

                        var patient = await _context.Patients.FindAsync(movement.PatientId);
                        if (patient != null)
                        {
                            patient.WardId = movement.ToWardId.Value;
                            _context.Update(patient);
                        }
                    }

                    _context.Update(movement);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientMovementExists(movement.PatientMovementId))
                        return NotFound();
                    else
                        throw;
                }
            }

            LoadDropDowns(movement.PatientId, movement.ToWardId, movement.ToBedId);
            return View(movement);
        }

        // -------------------- DELETE ------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var movement = await _context.PatientMovement
                .Include(p => p.Patient)
                .FirstOrDefaultAsync(m => m.PatientMovementId == id);
            return movement == null ? NotFound() : View(movement);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movement = await _context.PatientMovement.FindAsync(id);
            if (movement != null)
            {
                _context.PatientMovement.Remove(movement);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult GetBedsByWard(int wardId)
        {
            var beds = _context.Beds
                .Where(b => b.WardId == wardId && !b.IsOccupied)
                .Select(b => new { b.BedId, b.Name })
                .ToList();
            return Json(beds);
        }

        // -------------------- Helpers -----------------

        [HttpGet]
        public async Task<IActionResult> GetPatientLocation(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
            {
                return NotFound();
            }

            string location = patient.Ward?.Name ?? "Emergency";

            return Json(new { fromLocation = location });
        }

        private bool PatientMovementExists(int id)
        {
            return _context.PatientMovement.Any(e => e.PatientMovementId == id);
        }

        private void LoadDropDowns(int? selectedPatient, int? selectedWard, int? selectedBed)
        {
            var patients = _context.Patients
                .Where(p => p.IsActive)
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName })
                .ToList();
            ViewData["PatientId"] = new SelectList(patients, "Id", "FullName", selectedPatient);

            var wardLocations = _context.Ward.Select(w => w.Name).ToList();
            var tempLocations = new List<string>
            {
                "X-Ray",
                "Physiotherapy",
                "Radiology",
                "Operating Theatre",
                
                "Emergency"
            };
            ViewBag.Locations = new SelectList(wardLocations.Concat(tempLocations).Distinct());

            ViewBag.Wards = _context.Ward
                .Select(w => new { w.WardId, w.Name })
                .ToList();

            var beds = selectedWard.HasValue
                ? _context.Beds
                    .Where(b => b.WardId == selectedWard && !b.IsOccupied)
                    .Select(b => new { b.BedId, b.Name })
                    .ToList<object>()
                : new List<object>();

            ViewBag.Beds = new SelectList(beds, "BedId", "Name", selectedBed);
        }
    }
}

