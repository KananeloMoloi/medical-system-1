using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Models;

public partial class VisitSchedule
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey("Patient")]
    public int PatientId { get; set; }

    [Required]
    [ForeignKey("Doctor")]
    public Guid DoctorId { get; set; }

    [Required]
    public string ScheduleType { get; set; }

    [Required]
    public DateTime ScheduledDate { get; set; }
	public string? CancellationReason { get; set; }

    [StringLength(300,ErrorMessage ="Reason cannot exceed 300 characters.")]
	public string? Reason { get; set; }

    public bool? IsCompleted { get; set; }

    [Required]
    [StringLength(50, ErrorMessage = "Duration characters cannot exceed 50.")]
	public string Duration { get; set; }

    [Required]
	public string status { get; set; }

	public bool IsDeleted { get; set; }=true;

    public virtual ApplicationUser Doctor { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;
}
