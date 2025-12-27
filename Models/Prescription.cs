using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models
{
    public enum PrescriptionStatus
    {
        Pending,
        Proccessing,
        Forwarded,
        Processed,
        Delivered,
        Cancelled
    }
    public class Prescription
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Patient")]
		public int PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime IssuedDate { get; set; } = DateTime.Now;
        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Pending;
        public DateTime? UpdatedDate { get; set; }
        public string? CancellationReason { get; set; }
        public string? Notes { get; set; }



        // Navigation
        public Patient Patient { get; set; } = null!;
        public ApplicationUser Doctor { get; set; } = null!;
        public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
    }
}
