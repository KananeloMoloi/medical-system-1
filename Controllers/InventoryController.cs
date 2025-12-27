using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
    public class InventoryController : Controller
    {
        private readonly AppDbContext _context;

        public InventoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Inventory
        public async Task<IActionResult> Index()
        {
            var inventoryItems = await _context.Inventory
                .Include(i => i.Consumable)
                .Include(i => i.Medication)
                .ToListAsync();

            var viewModel = inventoryItems.Select(i => new InventoryViewModel
            {
                Id = i.Id,
                Name = i.Consumable != null ? i.Consumable.Name : i.Medication?.Name ?? "N/A",
                Category = i.Consumable != null ? "Consumable" : "Medication",
                Quantity = i.Quantity,
                ReorderLevel = i.ReorderLevel,
                AddedOn = i.LastUpdated
            }).ToList();

            return View(viewModel);
        }


        // GET: Inventory/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.Inventory
                .FirstOrDefaultAsync(m => m.Id == id);
            if (item == null) return NotFound();

            return View(item);
        }

        // GET: Inventory/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Inventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InventoryCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.ItemType == "Consumable")
            {
                var consumable = new Consumable
                {
                    Name = model.Name,
                    Description = model.Description ?? "",
                    UnitOfMeasure = model.UnitOfMeasure ?? ""
                };
                _context.Consumable.Add(consumable);
                _context.SaveChanges();

                var inv = new InventoryItem
                {
                    ConsumableId = consumable.Id,
                    Quantity = 0,
                    ReorderLevel = model.ReorderLevel
                };
                _context.Inventory.Add(inv);
            }
            else if (model.ItemType == "Medication")
            {
                var medication = new Medication
                {
                    Name = model.Name,
                    Description = model.Description ?? "",
                    DosageForm = model.DosageForm,
                    Strength = model.Strength
                };
                _context.Medication.Add(medication);
                _context.SaveChanges();

                var inv = new InventoryItem
                {
                    MedicationId = medication.Id,
                    Quantity = 0,
                    ReorderLevel = model.ReorderLevel
                };
                _context.Inventory.Add(inv);
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        // GET: Inventory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.Inventory.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Inventory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InventoryItem item)
        {
            if (id != item.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existingItem = await _context.Inventory.FindAsync(id);
                if (existingItem == null) return NotFound();

                // Update only the fields you actually want to edit
                existingItem.ReorderLevel = item.ReorderLevel;
                existingItem.LastUpdated = DateTime.Now;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }


        // GET: Inventory/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.Inventory
                .FirstOrDefaultAsync(m => m.Id == id);
            if (item == null) return NotFound();

            return View(item);
        }

        // POST: Inventory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Inventory.FindAsync(id);
            if (item != null)
            {
                _context.Inventory.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }

}
