using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;
using WebApplicationMVC.ViewModels.Consumables;

namespace WebApplicationMVC.Controllers
{
    public class MedicationController : Controller
    {
        private readonly AppDbContext _context;

        public MedicationController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var medication = await _context.Medication
                .Where(c => c.IsDiscontinued == false)
                .ToListAsync();

            var viewModel = new MedicationListViewModel
            {
                Items = medication.Select(m => new MedicationViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    DosageForm = m.DosageForm,
                    Strength = m.Strength,
                    IsDiscontinued = m.IsDiscontinued
                    // Add other relevant properties here
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddExistingToInventory()
        {
            var medication = await _context.Medication
                .Where(c => c.IsDiscontinued == false)
                .ToListAsync();

            var existingIds = await _context.Inventory
                .Where(i => i.MedicationId != null)
                .Select(i => i.MedicationId.Value)
                .ToListAsync();

            int addedCount = 0;

            foreach (var m in medication)
            {
                if (existingIds.Contains(m.Id)) continue;

                _context.Inventory.Add(new InventoryItem
                {
                    MedicationId = m.Id,
                    Quantity = 0
                });
                addedCount++;
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = $"{addedCount} medication added to inventory.";
            return RedirectToAction(nameof(Index));
        }


        public IActionResult Create()
        {
            ViewData["WardId"] = new SelectList(_context.Ward, "WardId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MedicationCreateViewModel medication)
        {

            if (ModelState.IsValid)
                try
                {
                    Medication newMedication = new Medication
                    {
                        Name = medication.Name,
                        Description = medication.Description,
                        DosageForm = medication.DosageForm,
                        Strength = medication.Strength,
                        IsDiscontinued = medication.IsDiscontinued
                    };

                    _context.Medication.Add(newMedication);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "");
                }
            ViewData["WardId"] = new SelectList(_context.Ward, "WardId", "Name");
            return View();
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medication = await _context.Medication.FindAsync(id);
            MedicationEditViewModel medview = new();
            if (medication == null)
            {
                return NotFound();
            }
            medview = new MedicationEditViewModel
            {
                Id = medication.Id,
                Name = medication.Name,
                Description = medication.Description,
                DosageForm = medication.DosageForm,
                Strength = medication.Strength,
                IsDiscontinued = medication.IsDiscontinued
            };

            return View(medview);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MedicationEditViewModel medication)
        {
            if (id != medication.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    Medication updatedMedication = new Medication
                    {
                        Id = medication.Id,
                        Name = medication.Name,
                        Description = medication.Description,
                        DosageForm = medication.DosageForm,
                        Strength = medication.Strength,
                        IsDiscontinued = medication.IsDiscontinued
                    };
                    _context.Medication.Update(updatedMedication);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicationExists(medication.Id))
                    {
                        return NotFound();
                    }
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(medication);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var medication = await _context.Medication.FirstOrDefaultAsync(m => m.Id == id);
            if (medication == null)
            {
                return NotFound();
            }

            return View(medication);
        }

        // POST: Medication/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medication = await _context.Medication.FindAsync(id);
            if (medication != null)
            {
                var item = await _context.Medication.FindAsync(id);
                if (item != null)
                {
                    medication.IsDiscontinued = true;
                    _context.Medication.Update(item);
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool MedicationExists(int id)
        {
            return _context.Medication.Any(e => e.Id == id);
        }
    }
}
