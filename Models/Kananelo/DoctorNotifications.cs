using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Models.Kananelo
{
	public class DoctorNotifications
	{
		[Key]
		public int NotificationId {  get; set; }

		[ForeignKey("Patient")]
		public int PatientId {  get; set; }
		[ForeignKey("ApplicationUser")]
		public Guid EmployeeID { get; set; }
		[ForeignKey("Ward")]
		public int WardId {  get; set; }

		[Required]
		public bool IsEmergency { get; set; }
		[Required]
		public string Message { get; set; } = null!;
		[Required]
		public DateTime CreatedAt { get; set; } = DateTime.Now;
		

		// date holders 

		public virtual Patient Patient { get; set; } = null!;
		public virtual ApplicationUser ApplicationUser { get; set; } = null!;
		public virtual Ward Ward { get; set; } = null!;
		//public virtual ApplicationRole Role { get; set; } = null!;
	}
}
