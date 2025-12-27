using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;
using WebApplicationMVC.ViewModels;

namespace WebApplicationMVC.Controllers
{
    [Authorize(Roles = "Stock,Admin,Manager")]
    public class StockDashboardController : Controller
    {
        private readonly AppDbContext _context;

        public StockDashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Inventory Statistics
            var totalInventoryItems = await _context.Inventory.CountAsync();
            var totalInventoryValue = await _context.Inventory.SumAsync(i => i.Quantity);

            var lowStockItems = await _context.Inventory
                .Where(i => i.Quantity <= i.ReorderLevel && i.Quantity > 0)
                .CountAsync();

            var outOfStockItems = await _context.Inventory
                .Where(i => i.Quantity <= 0)
                .CountAsync();

            // Stock Alerts Statistics
            var activeAlerts = await _context.StockAlerts
                .Where(a => !a.IsResolved)
                .CountAsync();

            var criticalAlerts = await _context.StockAlerts
                .Where(a => !a.IsResolved && a.CurrentQuantity <= 0)
                .CountAsync();

            var resolvedAlertsToday = await _context.StockAlerts
                .Where(a => a.IsResolved)
                .CountAsync();

            // Stock Requests Statistics
            var pendingRequests = await _context.StockRequest
                .Where(r => r.Status == StockRequestStatus.Pending)
                .CountAsync();

            var approvedRequestsToday = await _context.StockRequest
                .Where(r => r.Status == StockRequestStatus.Approved && r.ProcessedDate.HasValue && r.ProcessedDate.Value.Date == DateTime.Today)
                .CountAsync();

            var rejectedRequestsToday = await _context.StockRequest
                .Where(r => r.Status == StockRequestStatus.Rejected && r.ProcessedDate.HasValue && r.ProcessedDate.Value.Date == DateTime.Today)
                .CountAsync();

            // Supplier Orders Statistics
            var pendingOrders = await _context.SupplierOrders
                .Where(o => o.Status == SupplierOrderStatus.Pending)
                .CountAsync();

            var processingOrders = await _context.SupplierOrders
                .Where(o => o.Status == SupplierOrderStatus.Processed)
                .CountAsync();

            var deliveredOrdersThisWeek = await _context.SupplierOrders
                .Where(o => o.Status == SupplierOrderStatus.Delivered &&
                           o.RecievedAt >= DateTime.Today.AddDays(-7))
                .CountAsync();

            // Ward Consumables & Medications Statistics
            var totalWardConsumables = await _context.WardConsumable.SumAsync(wc => wc.Quantity);
            var totalWardMedications = await _context.WardMedication.SumAsync(wm => wm.Quantity);

            var lowStockWardConsumables = await _context.WardConsumable
                .Where(wc => wc.Quantity <= wc.ReorderLevel && wc.Quantity > 0)
                .CountAsync();

            var lowStockWardMedications = await _context.WardMedication
                .Where(wm => wm.Quantity <= wm.Threshold && wm.Quantity > 0)
                .CountAsync();

            // Recent Activities - Top 5 Stock Alerts
            var recentAlerts = await _context.StockAlerts
                .Include(a => a.InventoryItem).ThenInclude(i => i.Consumable)
                .Include(a => a.InventoryItem).ThenInclude(i => i.Medication)
                .Include(a => a.WardConsumable).ThenInclude(wc => wc.Consumable)
                .Include(a => a.WardConsumable).ThenInclude(wc => wc.Ward)
                .Include(a => a.WardMedication).ThenInclude(wm => wm.Medication)
                .Include(a => a.WardMedication).ThenInclude(wm => wm.Ward)
                .Where(a => !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .ToListAsync();

            // Recent Stock Requests - Top 5
            var recentRequests = await _context.StockRequest
                .Include(r => r.RequestedBy)
                .Include(r => r.Items).ThenInclude(i => i.WardConsumable).ThenInclude(wc => wc.Consumable)
                .Include(r => r.Items).ThenInclude(i => i.WardMedication).ThenInclude(wm => wm.Medication)
                .OrderByDescending(r => r.RequestedDate)
                .Take(5)
                .ToListAsync();

            // Recent Supplier Orders - Top 5
            var recentOrders = await _context.SupplierOrders
                .Include(o => o.Items).ThenInclude(i => i.Consumable)
                .Include(o => o.Items).ThenInclude(i => i.Medication)
                .OrderByDescending(o => o.OrderAt)
                .Take(5)
                .ToListAsync();

            // Low Stock Items Details - Top 10
            var lowStockItemsList = await _context.Inventory
                .Include(i => i.Consumable)
                .Include(i => i.Medication)
                .Where(i => i.Quantity <= i.ReorderLevel)
                .OrderBy(i => i.Quantity)
                .Take(10)
                .ToListAsync();

            // Build ViewModel
            var model = new StockDashboardViewModel
            {
                // Inventory Stats
                TotalInventoryItems = totalInventoryItems,
                TotalInventoryQuantity = totalInventoryValue,
                LowStockItems = lowStockItems,
                OutOfStockItems = outOfStockItems,

                // Stock Alerts Stats
                ActiveAlerts = activeAlerts,
                CriticalAlerts = criticalAlerts,
                ResolvedAlertsToday = resolvedAlertsToday,

                // Stock Requests Stats
                PendingRequests = pendingRequests,
                ApprovedRequestsToday = approvedRequestsToday,
                RejectedRequestsToday = rejectedRequestsToday,

                // Supplier Orders Stats
                PendingOrders = pendingOrders,
                ProcessingOrders = processingOrders,
                DeliveredOrdersThisWeek = deliveredOrdersThisWeek,

                // Ward Stats
                TotalWardConsumables = totalWardConsumables,
                TotalWardMedications = totalWardMedications,
                LowStockWardConsumables = lowStockWardConsumables,
                LowStockWardMedications = lowStockWardMedications,

                // Recent Activities
                RecentAlerts = recentAlerts,
                RecentStockRequests = recentRequests,
                RecentSupplierOrders = recentOrders,
                LowStockItemsList = lowStockItemsList
            };

            return View(model);
        }
    }
}
