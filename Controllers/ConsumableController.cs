using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels.Consumables;

namespace WebApplicationMVC.Controllers
{
    public class ConsumableController : Controller
    {
        private readonly AppDbContext _context;
        public ConsumableController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var consumables = await _context.Consumable
                .Where(c => c.IsActive == true)
                .ToListAsync();

            var viewModel = new ConsumableListViewModel
            {
                Items = consumables.Select(c => new ConsumableViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    UnitOfMeasure = c.UnitOfMeasure,
                    IsActive = c.IsActive,
                    CreatedOn = c.CreatedOn
                    // Add other relevant properties here
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> AddExistingToInventory()
        {
            var consumables = await _context.Consumable
                .Where(c => c.IsActive)
                .ToListAsync();

            var existingIds = await _context.Inventory
                .Where(i => i.ConsumableId != null)
                .Select(i => i.ConsumableId.Value)
                .ToListAsync();

            int addedCount = 0;

            foreach (var c in consumables)
            {
                if (existingIds.Contains(c.Id)) continue;

                _context.Inventory.Add(new InventoryItem
                {
                    ConsumableId = c.Id,
                    Quantity = 0
                });
                addedCount++;
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = $"{addedCount} consumables added to inventory.";
            return RedirectToAction(nameof(Index));
        }


        public IActionResult Create()
        {
            ViewData["WardId"] = new SelectList(_context.Ward, "WardId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ConsumableCreateViewModel consumable)
        {
            
            if (ModelState.IsValid)
                try
                {
                    Consumable newConsumable = new Consumable
                    {
                        Name = consumable.Name,
                        Description = consumable.Description,
                        UnitOfMeasure = consumable.UnitOfMeasure,
                        IsActive = consumable.IsActive
                    };

                    _context.Consumable.Add(newConsumable);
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

            var consumable = await _context.Consumable.FindAsync(id);
            ConsumableEditViewModel conview = new();
            if (consumable == null)
            {
                return NotFound();
            }
            conview = new ConsumableEditViewModel
            {
                Id = consumable.Id,
                Name = consumable.Name,
                Description = consumable.Description,
                UnitOfMeasure = consumable.UnitOfMeasure,
                IsActive = consumable.IsActive
            };

            return View(conview);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ConsumableEditViewModel consumable)
        {
            if (id != consumable.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    Consumable updatedConsumable = new Consumable
                    {
                        Id = consumable.Id,
                        Name = consumable.Name,
                        Description = consumable.Description,
                        UnitOfMeasure = consumable.UnitOfMeasure,
                        IsActive = consumable.IsActive
                    };
                    _context.Consumable.Update(updatedConsumable);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ConsumableExists(consumable.Id))
                    {
                        return NotFound();
                    }
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(consumable);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var consumable = await _context.Consumable.FirstOrDefaultAsync(m => m.Id == id);
            if (consumable == null)
            {
                return NotFound();
            }

            return View(consumable);
        }

        // POST: Consumables/Delete/5
        [HttpPost, ActionName("Deletet")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var consumable = await _context.Consumable.FindAsync(id);
            if (consumable != null)
            {
                var item = await _context.Consumable.FindAsync(id);
                if (item != null)
                {
                    consumable.IsActive = false;
                    _context.Consumable.Update(item);
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ConsumableExists(int id)
        {
            return _context.Consumable.Any(e => e.Id == id);
        }
    }
}
