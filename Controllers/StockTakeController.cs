                                                                                                                                                                                                                                                        using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels.WardtockTake;

namespace WebApplicationMVC.Controllers
{
    public class StockTakeController : Controller
    {
        private readonly AppDbContext _context;

        public StockTakeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: StockTake
        public IActionResult Index()
        {
            // Get Ward
            var Ward = _context.Ward.ToList();

            // Get ward consumables with consumable info
            var wardConsumables = _context.WardConsumable
                .Include(wc => wc.Consumable)
                .ToList();

            ViewBag.Ward = Ward;

            // Flatten for JS: simple list for data- attributes
            ViewBag.WardConsumables = wardConsumables.Select(wc => new
            {
                wc.Id,
                wc.WardId,
                Name = wc.Consumable.Name,
                wc.Quantity,
                wc.ReorderLevel
            }).ToList();

            return View(new WardtockTakeViewModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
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


        // POST: StockTake/SubmitStockTake
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitStockTake(WardtockTakeViewModel vm)
        {
            // Validate that items exist first
            if (vm.Items == null || !vm.Items.Any())
            {
                TempData["Error"] = "Please add at least one item to the stock take.";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["Error"] = "Validation errors: " + string.Join(", ", errors);
                return RedirectToAction("Index");
            }

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "User not authenticated.";
                return RedirectToAction("Index");
            }

            try
            {
                foreach (var item in vm.Items)
                {
                    var wc = await _context.WardConsumable
                        .Include(w => w.Consumable)
                        .FirstOrDefaultAsync(w => w.Id == item.WardConsumableId);

                    if (wc == null)
                    {
                        TempData["Error"] = $"Ward consumable with ID {item.WardConsumableId} not found.";
                        return RedirectToAction("Index");
                    }

                    // Find or create inventory item for this consumable
                    var inventoryItem = await _context.Inventory
                        .FirstOrDefaultAsync(i => i.ConsumableId == wc.ConsumableId);

                    if (inventoryItem == null)
                    {
                        inventoryItem = new InventoryItem
                        {
                            ConsumableId = wc.ConsumableId,
                            Quantity = 0,
                            ReorderLevel = wc.ReorderLevel,
                            LastUpdated = DateTime.Now
                        };
                        _context.Inventory.Add(inventoryItem);
                        await _context.SaveChangesAsync();
                    }

                    // Create StockTake record
                    var stockTake = new StockTake
                    {
                        InventoryItemId = inventoryItem.Id,
                        WardConsumableId = wc.Id,
                        QuantityCounted = item.CountedQuantity,
                        LastUpdate = vm.StockTakeDate,
                        Notes = item.Remarks,
                        PerformedById = Guid.Parse(userId)
                    };
                    _context.StockItem.Add(stockTake);

                    // Update ward consumable quantity
                    int difference = item.CountedQuantity - wc.Quantity;
                    wc.Quantity = item.CountedQuantity;
                    wc.LastUpdated = vm.StockTakeDate;

                    // Create stock transaction for the adjustment
                    if (difference != 0)
                    {
                        var transaction = new StockTransaction
                        {
                            StockItemId = stockTake.Id,
                            TransactionType = difference > 0 ? StockTransactionType.Restock : StockTransactionType.Adjustment,
                            Quantity = Math.Abs(difference),
                            TransactionDate = vm.StockTakeDate
                        };
                        _context.StockTransaction.Add(transaction);
                    }
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Stock take submitted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error submitting stock take: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // GET: StockTake/History
        public async Task<IActionResult> History(DateTime? fromDate, DateTime? toDate, int? wardId, string performedBy)
        {
            var query = _context.StockItem
                .Include(st => st.InventoryItem)
                    .ThenInclude(i => i.Consumable)
                .Include(st => st.WardConsumable)
                    .ThenInclude(wc => wc.Ward)
                .Include(st => st.PerformedBy)
                .AsQueryable();

            // Apply filters
            if (fromDate.HasValue)
            {
                query = query.Where(st => st.LastUpdate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(st => st.LastUpdate <= toDate.Value.AddDays(1));
            }

            if (wardId.HasValue && wardId.Value > 0)
            {
                query = query.Where(st => st.WardConsumable.WardId == wardId.Value);
            }

            if (!string.IsNullOrEmpty(performedBy))
            {
                query = query.Where(st => st.PerformedBy.FirstName.Contains(performedBy) ||
                                         st.PerformedBy.LastName.Contains(performedBy));
            }

            var stockTakes = await query
                .OrderByDescending(st => st.LastUpdate)
                .ToListAsync();

            // Get wards for filter dropdown
            ViewBag.Wards = await _context.Ward.OrderBy(w => w.Name).ToListAsync();
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            ViewBag.WardId = wardId;
            ViewBag.PerformedBy = performedBy;

            return View(stockTakes);
        }
    }
}
