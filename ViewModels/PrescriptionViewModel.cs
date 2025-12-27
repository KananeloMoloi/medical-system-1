using System.ComponentModel.DataAnnotations;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.ViewModels
{
    public class PrescriptionCreateViewModel
    {
        [Required]
        public int PatientId { get; set; }

        public string? Notes { get; set; }

        public Patient? Patient { get; set; }
        public List<WebApplicationMVC.Models.WardMedication> WardMedications { get; set; } = new();
        public List<WebApplicationMVC.Models.WardConsumable> WardConsumables { get; set; } = new();

        public List<PrescriptionItemInput>? Items { get; set; }
    }

    public class PrescriptionItemInput
    {
        [Required(ErrorMessage = "Item type is required")]
        public string Type { get; set; } = ""; // "Medication" or "Consumable"

        [Required(ErrorMessage = "Item selection is required")]
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Frequency is required")]
        public string Frequency { get; set; } = "";

        [Required(ErrorMessage = "Duration is required")]
        public string Duration { get; set; } = "";
    }

}
