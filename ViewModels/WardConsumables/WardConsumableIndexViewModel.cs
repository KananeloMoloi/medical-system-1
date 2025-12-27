using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplicationMVC.ViewModels.WardConsumables
{
    public class WardConsumableIndexViewModel
    {
        public List<WardConsumableViewModel> Items { get; set; } = new();
        public IEnumerable<SelectListItem> AvailableConsumables { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> AvailableWard { get; set; } = new List<SelectListItem>();
    }

}
