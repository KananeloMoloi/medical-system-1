using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplicationMVC.ViewModels.WardConsumables
{
    public class WardConsumableViewModel
    {
        public int Id { get; set; }

        public int ConsumableId { get; set; }
        public string ConsumableName { get; set; } = string.Empty;

        public int WardId { get; set; }
        public string WardName { get; set; } = string.Empty;

        public int Quantity { get; set; }
        public int ReorderLevel { get; set; }
        public DateTime LastUpdated { get; set; }

        // For dropdowns in Create/Edit
        public IEnumerable<SelectListItem> AvailableConsumables { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> AvailableWard { get; set; } = new List<SelectListItem>();
    }


}
