using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models
{
	public class CalenderNotifications
	{
		[Key]
		public int CalenderNotificationId { get; set; }
		[Required]
		public string EventTitle { get; set; } = null!;

		[Required]
		public DateOnly Date {  get; set; }
		[Required]
		public TimeOnly Time { get; set; }
		[Required]
		public string EventType { get; set; } = null!; //Either a surgery for docs or celebrations
		[Required]
		public string Priority { get; set; } = null!;// low,med, heigh priority
		[Required]
		public string Location { get; set; } = null!;

		public string Notes { get; set; } = null!;

		[Required]
		[ForeignKey("Role")]
		public Guid Roles { get; set; }

		public virtual ApplicationRole Role { get; set; } = null!;
	}
}
