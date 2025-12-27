using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Data;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Services
{
    public class StockAlertHelper
    {
        private readonly AppDbContext _context;

        public StockAlertHelper(AppDbContext context)
        {
            _context = context;
        }

        public async Task CheckAndCreateAlertsAsync()
        {
            var alertsToAdd = new List<StockAlert>();

            // --- 1️⃣ WARD CONSUMABLES ---
            var wardConsumables = await _context.WardConsumable
                .Include(w => w.Consumable)
                .Where(w => w.Quantity < w.ReorderLevel)
                .ToListAsync();

            foreach (var wc in wardConsumables)
            {
                bool alertExists = await _context.StockAlerts
                    .AnyAsync(a => a.WardConsumableId == wc.Id && !a.IsResolved);

                if (!alertExists)
                {
                    var inventoryItem = await _context.Inventory
                        .FirstOrDefaultAsync(i => i.ConsumableId == wc.ConsumableId);

                    if (inventoryItem != null)
                    {
                        alertsToAdd.Add(new StockAlert
                        {
                            WardConsumableId = wc.Id,
                            InventoryItemId = inventoryItem.Id,
                            CurrentQuantity = wc.Quantity,
                            ReorderLevel = wc.ReorderLevel
                        });
                    }
                }
            }

            // --- 2️⃣ WARD MEDICATIONS ---
            var wardMedications = await _context.WardMedication
                .Include(w => w.Medication)
                .Where(w => w.Quantity < w.Threshold)
                .ToListAsync();

            foreach (var wm in wardMedications)
            {
                bool alertExists = await _context.StockAlerts
                    .AnyAsync(a => a.WardMedicationId == wm.Id && !a.IsResolved);

                if (!alertExists)
                {
                    var inventoryItem = await _context.Inventory
                        .FirstOrDefaultAsync(i => i.MedicationId == wm.MedicationId);

                    if (inventoryItem != null)
                    {
                        alertsToAdd.Add(new StockAlert
                        {
                            WardMedicationId = wm.Id,
                            InventoryItemId = inventoryItem.Id,
                            CurrentQuantity = wm.Quantity,
                            ReorderLevel = wm.Threshold
                        });
                    }
                }
            }

            // --- 3️⃣ INVENTORY ITEMS (global stock) ---
            var inventoryItems = await _context.Inventory
                .Where(i => i.Quantity < i.ReorderLevel)
                .ToListAsync();

            foreach (var inv in inventoryItems)
            {
                bool alertExists = await _context.StockAlerts
                    .AnyAsync(a => a.InventoryItemId == inv.Id && !a.IsResolved);

                if (!alertExists)
                {
                    alertsToAdd.Add(new StockAlert
                    {
                        InventoryItemId = inv.Id,
                        CurrentQuantity = inv.Quantity,
                        ReorderLevel = inv.ReorderLevel
                    });
                }
            }

            // --- SAVE ---
            if (alertsToAdd.Any())
            {
                _context.StockAlerts.AddRange(alertsToAdd);
                await _context.SaveChangesAsync();
            }
        }
    }
}
