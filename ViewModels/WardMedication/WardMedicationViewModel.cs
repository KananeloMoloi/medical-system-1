using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.ViewModels.WardMedication
{
    public class WardMedicationViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a medication")]
        [Display(Name = "Medication")]
        public int MedicationId { get; set; }

        [Display(Name = "Medication")]
        public string MedicationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a ward")]
        [Display(Name = "Ward")]
        public int WardId { get; set; }

        [Display(Name = "Ward")]
        public string WardName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a positive number")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Threshold is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Threshold must be a positive number")]
        [Display(Name = "Threshold")]
        public int Threshold { get; set; }

        public List<SelectListItem> AvailableMedications { get; set; } = new();
        public List<SelectListItem> AvailableWards { get; set; } = new();
    }
}
