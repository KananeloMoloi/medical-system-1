using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.ViewModels.Consumables
{
    public class ConsumableEditViewModel
    {
        [Required(ErrorMessage = "Id is required.")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(256, ErrorMessage = "Name cannot exceed 256 characters.")]
        public string Name { get; set; } = null!;
        [StringLength(512, ErrorMessage = "Description cannot exceed 512 characters.")]
        public string? Description { get; set; }
        [StringLength(100, ErrorMessage = "Unit of measure cannot exceed 100 characters.")]
        public string? UnitOfMeasure { get; set; }
        [Display(Name = "Active?")]
        public bool IsActive { get; set; } = true;
    }
}
