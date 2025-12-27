using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.Extensions.Msal;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class WardController : Controller
    {
        private readonly AppDbContext _context;

        public WardController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Ward
        
        public async Task<IActionResult> Index(string searchString)
        {
            
            ViewData["CurrentFilter"] = searchString;

            
            var wards = from w in _context.Ward.Include(w => w.Beds)
                        select w;

            
            if (!String.IsNullOrEmpty(searchString))
            {
                wards = wards.Where(w => w.Name.Contains(searchString));
            }

            return View(await wards.ToListAsync());
        }

        // GET: Ward/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ward = await _context.Ward
                .Include(w => w.Beds!)
                    .ThenInclude(b => b.Patient)
                        .ThenInclude(p => p!.Doctor)
                .FirstOrDefaultAsync(w => w.WardId == id);

            if (ward == null) return NotFound();

            return View(ward);
        }

        // GET: Ward/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ward/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("WardId,Name,TotalBeds")] Ward ward)
        {
            if (ward == null) return BadRequest("Ward data is required.");

            if (ModelState.IsValid)
            {
                // Set available beds = total beds initially
                ward.AvailableBeds = ward.TotalBeds;
                _context.Add(ward);
                await _context.SaveChangesAsync();

                // Auto-generate beds for the ward
                for (int i = 1; i <= ward.TotalBeds; i++)
                {
                    var bed = new Bed
                    {
                        Name = $"{ward.Name}-Bed-{i}",
                        WardId = ward.WardId,
                        IsOccupied = false
                    };
                    _context.Beds.Add(bed);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(ward);
        }

        // GET: Ward/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ward = await _context.Ward
                .Include(w => w.Beds)
                .FirstOrDefaultAsync(w => w.WardId == id);

            if (ward == null) return NotFound();

            return View(ward);
        }

        // POST: Ward/Edit/5
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("WardId,Name,TotalBeds")] Ward ward)
        {
            if (ward == null) return BadRequest("Ward data is required.");
            if (id != ward.WardId) return NotFound();

            var existingWard = await _context.Ward
                .Include(w => w.Beds)
                .FirstOrDefaultAsync(w => w.WardId == id);

            if (existingWard == null) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    int occupiedBeds = existingWard.Beds.Count(b => b.IsOccupied);

                    if (ward.TotalBeds < occupiedBeds)
                    {
                        ModelState.AddModelError("TotalBeds", $"Cannot set total beds to {ward.TotalBeds}. There are already {occupiedBeds} occupied beds.");
                        return View(existingWard);
                    }

                    existingWard.Name = ward.Name;

                    if (ward.TotalBeds > existingWard.TotalBeds)
                    {
                        int newBedsCount = ward.TotalBeds - existingWard.TotalBeds;
                        for (int i = 1; i <= newBedsCount; i++)
                        {
                            var bed = new Bed
                            {
                                Name = $"{existingWard.Name}-Bed-{existingWard.TotalBeds + i}",
                                WardId = existingWard.WardId,
                                IsOccupied = false
                            };
                            _context.Beds.Add(bed);
                        }
                    }
                    else if (ward.TotalBeds < existingWard.TotalBeds)
                    {
                        int bedsToRemoveCount = existingWard.TotalBeds - ward.TotalBeds;
                        var bedsToRemove = existingWard.Beds
                            .Where(b => !b.IsOccupied)
                            .Take(bedsToRemoveCount)
                            .ToList();

                        _context.Beds.RemoveRange(bedsToRemove);
                    }

                    existingWard.TotalBeds = ward.TotalBeds;
                    existingWard.AvailableBeds = ward.TotalBeds - occupiedBeds;

                    _context.Update(existingWard);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WardExists(ward.WardId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            existingWard.Name = ward.Name;
            existingWard.TotalBeds = ward.TotalBeds;
            return View(existingWard);
        }

        // GET: Ward/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ward = await _context.Ward.FirstOrDefaultAsync(m => m.WardId == id);
            if (ward == null) return NotFound();

            return View(ward);
        }

        // POST: Ward/Delete/5
        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ward = await _context.Ward
                .Include(w => w.Beds)
                .FirstOrDefaultAsync(w => w.WardId == id);

            if (ward == null)
            {
                return RedirectToAction(nameof(Index));
            }

            
            var patientsInWard = await _context.Patients
                .Where(p => p.WardId == id)
                .ToListAsync();

            if (patientsInWard.Any())
            {
                
                var patientNames = string.Join(", ", patientsInWard.Select(p => $"{p.FirstName} {p.LastName}"));
                TempData["ErrorMessage"] = $"Cannot delete Ward '{ward.Name}'. It must be empty. The following patient(s) are still assigned to it: {patientNames}. Please edit or transfer these patients first.";
                return RedirectToAction(nameof(Index));
            }

            
            var bedIds = ward.Beds.Select(b => b.BedId).ToList();

            
            var bedMovements = await _context.PatientMovement
                .Where(pm => pm.ToBedId != null && bedIds.Contains((int)pm.ToBedId))
                .ToListAsync();
            foreach (var movement in bedMovements) { movement.ToBedId = null; _context.Update(movement); }

            var fromWardMovements = await _context.PatientMovement
                .Where(pm => pm.FromWardId == id)
                .ToListAsync();
            foreach (var movement in fromWardMovements) { movement.FromWardId = null; _context.Update(movement); }

            var toWardMovements = await _context.PatientMovement
                .Where(pm => pm.ToWardId == id)
                .ToListAsync();
            
            foreach (var movement in toWardMovements) { movement.ToWardId = null; _context.Update(movement); }

            await _context.SaveChangesAsync(); 

            
            foreach (var bed in ward.Beds.Where(b => b.PatientId != null))
            {
                bed.PatientId = null;
                _context.Update(bed);
            }
            await _context.SaveChangesAsync(); 

            
            _context.Beds.RemoveRange(ward.Beds); // Delete all beds
            _context.Ward.Remove(ward);           // Delete the ward

            await _context.SaveChangesAsync(); 

            TempData["SuccessMessage"] = $"Ward '{ward.Name}' and its beds were successfully deleted.";
            return RedirectToAction(nameof(Index));
        }

        private bool WardExists(int id)
        {
            return _context.Ward.Any(e => e.WardId == id);
        }
    }
}

