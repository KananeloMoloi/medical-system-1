using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Services;
using WebApplicationMVC.ViewModels.StockAlert;
using WebApplicationMVC.ViewModels.WardConsumables;

namespace WebApplicationMVC.Controllers
{
    public class WardConsumablesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly StockAlertHelper _stockAlertHelper;

        public WardConsumablesController(AppDbContext context, StockAlertHelper stockAlertHelper)
        {
            _context = context;
            _stockAlertHelper = stockAlertHelper;
        }



        // GET: WardConsumables
        public async Task<IActionResult> Index()
        {
            //I am check if the alert exists before doing one.
            await _stockAlertHelper.CheckAndCreateAlertsAsync();



            var items = await _context.WardConsumable
                .Include(wc => wc.Consumable)
                .Include(wc => wc.Ward)
                .Select(wc => new WardConsumableViewModel
                {
                    Id = wc.Id,
                    ConsumableId = wc.ConsumableId,
                    ConsumableName = wc.Consumable.Name,
                    WardId = wc.WardId,
                    WardName = wc.Ward.Name ?? string.Empty,
                    Quantity = wc.Quantity,
                    ReorderLevel = wc.ReorderLevel,
                    LastUpdated = wc.LastUpdated
                })
                .ToListAsync();

            var vm = new WardConsumableIndexViewModel
            {
                Items = items,
                AvailableConsumables = _context.Consumable
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList(),
                AvailableWard = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList()
            };

            return View(vm);
        }

        // GET: WardConsumables/Create
        public IActionResult Create()
        {
            var vm = new WardConsumableViewModel
            {
                AvailableConsumables = _context.Consumable
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList(),
                AvailableWard = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList()
            };

            return View(vm);
        }

        // POST: WardConsumables/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WardConsumableViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableConsumables = _context.Consumable
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList();
                vm.AvailableWard = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList();
                return View(vm);
            }

            var entity = new WardConsumable
            {
               
                ConsumableId = vm.ConsumableId,
                WardId = vm.WardId,
                Quantity = vm.Quantity,
                ReorderLevel = vm.ReorderLevel,
                LastUpdated = DateTime.Now
            };

            _context.WardConsumable.Add(entity);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: WardConsumables/Edit/5
        public async Task<IActionResult> Edit(int wardId, int consumableId)
        {
            var wc = await _context.WardConsumable
                .FirstOrDefaultAsync(w => w.WardId == wardId && w.ConsumableId == consumableId);

            if (wc == null) return NotFound();

            var vm = new WardConsumableViewModel
            {
                Id = wc.Id,
                ConsumableId = wc.ConsumableId,
                WardId = wc.WardId,
                Quantity = wc.Quantity,
                ReorderLevel = wc.ReorderLevel,
                LastUpdated = wc.LastUpdated,
                AvailableConsumables = _context.Consumable
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList(),
                AvailableWard = _context.Ward
                    .Select(w => new SelectListItem { Value = w.WardId.ToString(), Text = w.Name })
                    .ToList()
            };

            return View(vm);
        }

        // POST: WardConsumables/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(WardConsumableViewModel vm)
        {
            var wc = await _context.WardConsumable
                .FirstOrDefaultAsync(w => w.WardId == vm.WardId && w.ConsumableId == vm.ConsumableId);

            if (wc == null) return NotFound();

            wc.Quantity = vm.Quantity;
            wc.ReorderLevel = vm.ReorderLevel;
            wc.LastUpdated = vm.LastUpdated;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: WardConsumables/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int wardId, int consumableId)
        {
            var wc = await _context.WardConsumable
                .Include(w => w.Consumable)
                .Include(w => w.Ward)
                .FirstOrDefaultAsync(w => w.WardId == wardId && w.ConsumableId == consumableId);

            if (wc == null) return NotFound();

            var vm = new WardConsumableViewModel
            {
                Id = wc.Id,
                WardId = wc.WardId,
                ConsumableId = wc.ConsumableId,
                ConsumableName = wc.Consumable.Name,
                WardName = wc.Ward.Name ?? string.Empty,
                Quantity = wc.Quantity,
                ReorderLevel = wc.ReorderLevel,
                LastUpdated = wc.LastUpdated
            };

            return View(vm);
        }

        // POST: WardConsumables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int wardId, int consumableId)
        {
            var wc = await _context.WardConsumable
                .FirstOrDefaultAsync(w => w.WardId == wardId && w.ConsumableId == consumableId);

            if (wc == null) return NotFound();

            _context.WardConsumable.Remove(wc);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
