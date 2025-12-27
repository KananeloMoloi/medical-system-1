using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models
{
    public class Address
    {
        [Key]
        public Guid Id { get; set; }

        // FK to ApplicationUser
        [Required]
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; } = null!;

        // FK to Patient i kept the typo to match existing DB column
        [Required]
        public int PatientdId { get; set; }

        [ForeignKey(nameof(PatientdId))]
        public virtual Patient Patient { get; set; } = null!;

        [Required, StringLength(100)]
        public string Street { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string City { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Province { get; set; }

        [Required, StringLength(20)]
        public string PostalCode { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Country { get; set; } = "South Africa";

        public bool IsActive { get; set; } = true;

        // Audit Columns
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? ModifiedOn { get; set; }
    }
}
