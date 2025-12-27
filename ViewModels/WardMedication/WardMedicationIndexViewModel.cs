using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplicationMVC.ViewModels.WardMedication
{
    public class WardMedicationIndexViewModel
    {
        public List<WardMedicationViewModel> Items { get; set; } = new();
        public List<SelectListItem> AvailableMedications { get; set; } = new();
        public List<SelectListItem> AvailableWards { get; set; } = new();
    }
}
