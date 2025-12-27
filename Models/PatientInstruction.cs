using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Models;

public partial class PatientInstruction
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("PatientVisit")]
	public int VisitId { get; set; }

    [Required]
    [StringLength(300,ErrorMessage ="Instructions cannot exceed 300 characters.")]
	public string InstructionText { get; set; } = null!;

	//Care Category
	public string? Category { get; set; }//General,	//Medication,
										 //   Diet,
										 //   Exercise,
										 //   PostSurgery,
										 //   FollowUp
										 //other
	public string? OtherDetails { get; set; }
	public string Status { get; set; } //Active, Completed, Cancelled,Draft
	public string? CancellationReason { get; set; }
	public DateTime? ValidUntil { get; set; }
	public bool IsDeleted { get; set; } = true;
    public DateTime CreatedAt { get; set; }
	public Guid DoctorId { get; set; }

	public DateTime? CompletedAt { get; set; }

	public virtual ApplicationUser Doctor { get; set; }

	public virtual PatientVisit Visit { get; set; } = null!;

    //Kananelo
    public virtual ICollection<MedicineSchedule> MedicineSchedules { get; set; } = new List<MedicineSchedule>();
}
