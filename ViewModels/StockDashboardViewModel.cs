using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
    public class StockDashboardViewModel
    {
        // Inventory Statistics
        public int TotalInventoryItems { get; set; }
        public int TotalInventoryQuantity { get; set; }
        public int LowStockItems { get; set; }
        public int OutOfStockItems { get; set; }

        // Stock Alerts Statistics
        public int ActiveAlerts { get; set; }
        public int CriticalAlerts { get; set; }
        public int ResolvedAlertsToday { get; set; }

        // Stock Requests Statistics
        public int PendingRequests { get; set; }
        public int ApprovedRequestsToday { get; set; }
        public int RejectedRequestsToday { get; set; }

        // Supplier Orders Statistics
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int DeliveredOrdersThisWeek { get; set; }

        // Ward Statistics
        public int TotalWardConsumables { get; set; }
        public int TotalWardMedications { get; set; }
        public int LowStockWardConsumables { get; set; }
        public int LowStockWardMedications { get; set; }

        // Recent Activities
        public List<Models.StockAlert> RecentAlerts { get; set; } = new List<Models.StockAlert>();
        public List<Models.StockRequest> RecentStockRequests { get; set; } = new List<Models.StockRequest>();
        public List<Models.SupplierOrder> RecentSupplierOrders { get; set; } = new List<Models.SupplierOrder>();
        public List<Models.InventoryItem> LowStockItemsList { get; set; } = new List<Models.InventoryItem>();
    }
}
