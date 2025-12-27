using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class SupplierOrdersController : Controller
    {
        private readonly AppDbContext _context;

        public SupplierOrdersController(AppDbContext context)
        {
            _context = context;
        }
        // GET: SupplierOrders
        public async Task<IActionResult> Index()
        {
            var supplierOrders = await _context.SupplierOrders
                .Include(o => o.Items)
                    .ThenInclude(i => i.Consumable)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Medication)
                .ToListAsync();

            return View(supplierOrders);
        }


        // GET: SupplierOrders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.SupplierOrders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null) return NotFound();

            return View(order);
        }

        // GET: SupplierOrders/Create
        public IActionResult Create()
        {
            // Prepare a SupplierOrder with one empty item so the view can bind to Items[0].*
            var order = new SupplierOrder
            {
                Items = new List<SupplierOrderItem> { new SupplierOrderItem() }
            };
            return View(order);
        }

        // POST: SupplierOrders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplierOrder order)
        {
            if (ModelState.IsValid)
            {
                order.OrderAt = DateTime.UtcNow;
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // GET: SupplierOrders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.SupplierOrders.FindAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        // POST: SupplierOrders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SupplierOrder updatedOrder)
        {
            if (id != updatedOrder.Id) return NotFound();

            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index));

            try
            {
                // Load existing order with items
                var order = await _context.SupplierOrders
                    .Include(o => o.Items)
                        .ThenInclude(i => i.Consumable)
                    .Include(o => o.Items)
                        .ThenInclude(i => i.Medication)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null) return NotFound();

                // Check if the status is *changing* from anything else → Delivered
                bool justDelivered = order.Status != SupplierOrderStatus.Delivered &&
                                     updatedOrder.Status == SupplierOrderStatus.Delivered;

                // Always update the status to match the new one
                order.Status = updatedOrder.Status;

                if (justDelivered)
                {
                    // Update received date
                    order.RecievedAt = DateTime.UtcNow;

                    foreach (var item in order.Items)
                    {
                        // 1️⃣ Update inventory
                        if (item.ConsumableId.HasValue)
                        {
                            var inventoryItem = await _context.Inventory
                                .FirstOrDefaultAsync(ii => ii.ConsumableId == item.ConsumableId);

                            if (inventoryItem != null)
                                inventoryItem.Quantity += item.Quantity;
                        }
                        else if (item.MedicationId.HasValue)
                        {
                            var inventoryItem = await _context.Inventory
                                .FirstOrDefaultAsync(ii => ii.MedicationId == item.MedicationId);

                            if (inventoryItem != null)
                                inventoryItem.Quantity += item.Quantity;
                        }

                        // 2️⃣ Resolve any linked stock alerts
                        if (item.StockAlertId.HasValue)
                        {
                            var alert = await _context.StockAlerts.FindAsync(item.StockAlertId.Value);
                            if (alert != null)
                                alert.IsResolved = true;
                        }
                    }
                }

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.SupplierOrders.Any(e => e.Id == updatedOrder.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }



        // GET: SupplierOrders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.SupplierOrders
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null) return NotFound();

            return View(order);
        }

        // POST: SupplierOrders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.SupplierOrders.FindAsync(id);
            if (order != null)
            {
                _context.SupplierOrders.Remove(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: SupplierOrders/GetItems/5
        [HttpGet]
        public async Task<IActionResult> GetItems(int id)
        {
            var order = await _context.SupplierOrders
                .Include(o => o.Items)
                    .ThenInclude(i => i.Consumable)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Medication)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            var items = order.Items.Select(item => new
            {
                Name = item.Consumable?.Name ?? item.Medication?.Name ?? "Unknown Item",
                Quantity = item.Quantity,
                Type = item.Consumable != null ? "Consumable" : "Medication"
            }).ToList();

            return Json(items);
        }
    }
}
