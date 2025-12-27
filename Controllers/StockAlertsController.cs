using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.Services;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
    [Authorize]
    public class StockAlertsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly StockAlertHelper _stockAlertHelper;

        public StockAlertsController(AppDbContext context, StockAlertHelper stockAlertHelper)
        {
            _context = context;
            _stockAlertHelper = stockAlertHelper;
        }

        public async Task<IActionResult> Index()
        {
            // Auto-create stock alerts for low inventory
            await _stockAlertHelper.CheckAndCreateAlertsAsync();

            // Active (unresolved) alerts
            var alerts = await _context.StockAlerts
                .Include(a => a.WardMedication).ThenInclude(m => m.Medication)
                .Include(a => a.WardMedication).ThenInclude(m => m.Ward)
                .Include(a => a.WardConsumable).ThenInclude(c => c.Consumable)
                .Include(a => a.WardConsumable).ThenInclude(c => c.Ward)
                .Include(a => a.InventoryItem).ThenInclude(i => i.Consumable)
                .Include(a => a.InventoryItem).ThenInclude(i => i.Medication)
                .Where(a => !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            // ✅ Summary data
            ViewBag.LowStockCount = alerts.Count(a => a.CurrentQuantity < a.ReorderLevel && a.CurrentQuantity > 0);
            ViewBag.OutOfStockCount = alerts.Count(a => a.CurrentQuantity <= 0);

            // ✅ Resolved alerts (instead of "Expiring Soon")
            ViewBag.ExpiringSoonCount = await _context.StockAlerts.CountAsync(a => a.IsResolved);

            // ✅ Pending supplier orders
            ViewBag.PendingOrdersCount = await _context.SupplierOrders
                .CountAsync(o => o.Status == SupplierOrderStatus.Pending);

            return View(alerts);
        }



        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var alert = await _context.StockAlerts
                .Include(a => a.WardMedication).ThenInclude(m => m.Medication)
                .Include(a => a.WardConsumable).ThenInclude(c => c.Consumable)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alert == null) return NotFound();

            return View(alert);
        }

        [HttpGet]
        public async Task<IActionResult> RequestStock(int id)
        {
            var alert = await _context.StockAlerts
                .Include(a => a.WardMedication).ThenInclude(m => m.Medication)
                .Include(a => a.WardConsumable).ThenInclude(c => c.Consumable)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alert == null)
                return NotFound();

            var viewModel = new StockRequestViewModel
            {
                AlertId = alert.Id,
                ItemName = alert.WardMedication?.Medication.Name ?? alert.WardConsumable?.Consumable.Name ?? "Unknown",
                CurrentQuantity = alert.CurrentQuantity,
                ReorderLevel = alert.ReorderLevel
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestStock(StockRequestViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var alert = await _context.StockAlerts
                .Include(a => a.WardMedication)
                .Include(a => a.WardConsumable)
                .FirstOrDefaultAsync(a => a.Id == model.AlertId);

            if (alert == null)
            {
                TempData["Message"] = "Alert not found.";
                return RedirectToAction(nameof(Index));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid requesterId))
            {
                TempData["Message"] = "User not authenticated.";
                return RedirectToAction(nameof(Index));
            }

            var stockRequest = new StockRequest
            {
                RequestedById = requesterId,
                RequestedDate = DateTime.Now,
                Status = StockRequestStatus.Pending
            };

            var item = new StockRequestItem
            {
                RequestedQuantity = model.RequestedQuantity,
                Reason = model.Reason,
                WardConsumableId = alert.WardConsumableId,
                WardMedicationId = alert.WardMedicationId
            };

            stockRequest.Items.Add(item);
            _context.StockRequest.Add(stockRequest);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Stock request submitted successfully.";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(int AlertId, int? ConsumableId, int? MedicationId, int Quantity)
        {
            if (Quantity <= 0)
            {
                TempData["Message"] = "Quantity must be greater than zero.";
                return RedirectToAction(nameof(Index));
            }

            // Optionally, mark the alert as "Processed" or keep it open
            var alert = await _context.StockAlerts.FindAsync(AlertId);

            if (alert == null)
            {
                TempData["Message"] = "Alert not found.";
                return RedirectToAction(nameof(Index));
            }

            // Create a new supplier order
            var order = new SupplierOrder
            {
                Status = SupplierOrderStatus.Pending,
                OrderAt = DateTime.Now,
                Items = new List<SupplierOrderItem>
                {
                    new SupplierOrderItem
                    {
                        ConsumableId = ConsumableId,
                        MedicationId = MedicationId,
                        Quantity = Quantity,
                        StockAlertId = (int)alert.Id
                    }
                }
            };

            _context.SupplierOrders.Add(order);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Supplier order created successfully.";
            return RedirectToAction(nameof(Index));
        }



    }
}