using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Services;
using WebApplicationMVC.ViewModels.WardMedication;

namespace WebApplicationMVC.Controllers
{
    public class WardMedicationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly StockAlertHelper _stockAlertHelper;

        public WardMedicationController(AppDbContext context, StockAlertHelper stockAlertHelper)
        {
            _context = context;
            _stockAlertHelper = stockAlertHelper;
        }


        // GET: WardMedication
        public async Task<IActionResult> Index()
        {
            // Auto-create stock alerts for low medication inventory
            await _stockAlertHelper.CheckAndCreateAlertsAsync();


            var items = await _context.WardMedication
                .Include(wm => wm.Medication)
                .Include(wm => wm.Ward)
                .Select(wm => new WardMedicationViewModel
                {
                    Id = wm.Id,
                    MedicationId = wm.MedicationId,
                    MedicationName = wm.Medication.Name,
                    WardId = wm.WardId,
                    WardName = wm.Ward.Name ?? string.Empty,
                    Quantity = wm.Quantity,
                    Threshold = wm.Threshold
                })
                .ToListAsync();

            var vm = new WardMedicationIndexViewModel
            {
                Items = items,
                AvailableMedications = _context.Medication
                    .Where(m => !m.IsDiscontinued)
                    .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Name })
                    .ToList(),
                AvailableWards = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList()
            };

            return View(vm);
        }

        // GET: WardMedication/Create
        public IActionResult Create()
        {
            var vm = new WardMedicationViewModel
            {
                AvailableMedications = _context.Medication
                    .Where(m => !m.IsDiscontinued)
                    .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Name })
                    .ToList(),
                AvailableWards = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList()
            };

            return View(vm);
        }

        // POST: WardMedication/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WardMedicationViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableMedications = _context.Medication
                    .Where(m => !m.IsDiscontinued)
                    .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Name })
                    .ToList();
                vm.AvailableWards = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList();
                return View(vm);
            }

            // Check if this medication is already assigned to this ward
            var exists = await _context.WardMedication
                .AnyAsync(wm => wm.WardId == vm.WardId && wm.MedicationId == vm.MedicationId);

            if (exists)
            {
                ModelState.AddModelError("", "This medication is already assigned to this ward.");
                vm.AvailableMedications = _context.Medication
                    .Where(m => !m.IsDiscontinued)
                    .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Name })
                    .ToList();
                vm.AvailableWards = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList();
                return View(vm);
            }

            var entity = new WardMedication
            {
                MedicationId = vm.MedicationId,
                WardId = vm.WardId,
                Quantity = 0,
                Threshold = vm.Threshold
            };

            _context.WardMedication.Add(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ward medication added successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: WardMedication/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var wm = await _context.WardMedication
                .Include(w => w.Medication)
                .Include(w => w.Ward)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (wm == null) return NotFound();

            var vm = new WardMedicationViewModel
            {
                Id = wm.Id,
                MedicationId = wm.MedicationId,
                MedicationName = wm.Medication.Name,
                WardId = wm.WardId,
                WardName = wm.Ward.Name ?? string.Empty,
                Quantity = wm.Quantity,
                AvailableMedications = _context.Medication
                    .Where(m => !m.IsDiscontinued)
                    .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Name })
                    .ToList(),
                AvailableWards = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList()
            };

            return View(vm);
        }

        // POST: WardMedication/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WardMedicationViewModel vm)
        {
            if (id != vm.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                vm.AvailableMedications = _context.Medication
                    .Where(m => !m.IsDiscontinued)
                    .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Name })
                    .ToList();
                vm.AvailableWards = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList();
                return View(vm);
            }

            var wm = await _context.WardMedication.FindAsync(id);
            if (wm == null) return NotFound();

            wm.Quantity = vm.Quantity;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ward medication updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await WardMedicationExists(id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: WardMedication/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var wm = await _context.WardMedication
                .Include(w => w.Medication)
                .Include(w => w.Ward)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (wm == null) return NotFound();

            var vm = new WardMedicationViewModel
            {
                Id = wm.Id,
                MedicationName = wm.Medication.Name,
                WardName = wm.Ward.Name ?? string.Empty,
                Quantity = wm.Quantity
            };

            return View(vm);
        }

        // POST: WardMedication/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var wm = await _context.WardMedication.FindAsync(id);
            if (wm == null) return NotFound();

            _context.WardMedication.Remove(wm);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ward medication removed successfully!";
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> WardMedicationExists(int id)
        {
            return await _context.WardMedication.AnyAsync(e => e.Id == id);
        }
    }
}
