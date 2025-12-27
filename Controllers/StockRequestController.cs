using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    [Authorize]
    public class StockRequestController : Controller
    {
        private readonly AppDbContext _context;

        public StockRequestController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _context.StockRequest
                .Include(r => r.RequestedBy)
                .Include(r => r.ProcessedBy)
                .Include(r => r.Items).ThenInclude(i => i.WardConsumable).ThenInclude(c => c.Consumable)
                .Include(r => r.Items).ThenInclude(i => i.WardMedication).ThenInclude(m => m.Medication)
                .ToListAsync();

            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, List<StockRequestItem> items)
        {
            var request = await _context.StockRequest
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid processorId))
            {
                TempData["Message"] = "User not authenticated.";
                return RedirectToAction(nameof(Index));
            }

            request.Status = StockRequestStatus.Approved;
            request.ProcessedDate = DateTime.Now;
            request.ProcessedById = processorId;

            foreach (var item in request.Items)
            {
                var updated = items.FirstOrDefault(i => i.Id == item.Id);
                if (updated != null)
                {
                    item.ApprovedQuantity = updated.ApprovedQuantity;
                }

                if (item.WardConsumableId.HasValue)
                {
                    var wc = await _context.WardConsumable.FindAsync(item.WardConsumableId);
                    wc.Quantity += item.ApprovedQuantity;

                    var inventory = await _context.Inventory
                        .FirstOrDefaultAsync(i => i.ConsumableId == wc.ConsumableId);

                    if (inventory != null && inventory.Quantity >= item.ApprovedQuantity)
                    {
                        inventory.Quantity -= item.ApprovedQuantity;
                        item.Status = StockRequestStatus.Approved;
                    }
                    else
                    {
                        item.Status = StockRequestStatus.Rejected;
                        item.Reason = "Insufficient inventory";
                    }
                }

                var alert = await _context.StockAlerts
                    .FirstOrDefaultAsync(a =>
                        (item.WardConsumableId.HasValue && a.WardConsumableId == item.WardConsumableId && !a.IsResolved) ||
                        (item.WardMedicationId.HasValue && a.WardMedicationId == item.WardMedicationId && !a.IsResolved));

                if (alert != null) alert.IsResolved = true;
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = "Request approved.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var request = await _context.StockRequest.FindAsync(id);
            if (request == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid processorId))
            {
                TempData["Message"] = "User not authenticated.";
                return RedirectToAction(nameof(Index));
            }

            request.Status = StockRequestStatus.Rejected;
            request.ProcessedDate = DateTime.Now;
            request.ProcessedById = processorId;

            await _context.SaveChangesAsync();
            TempData["Message"] = "Request rejected.";
            return RedirectToAction(nameof(Index));
        }
    }
}