using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Models;

public partial class DischargeInstruction
{
	
	public int Id { get; set; }

	
	public int PatientId { get; set; }

    public Guid DoctorId { get; set; }

	//Timestamp when the discharge instruction was created
	
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? FollowUpDate { get; set; }
	public DateTime? DischargeDate { get; set; }

	//Soft delete flag
	public bool IsDeleted{get;set;}=true;
	//Content fields
	public string? DiagnosisSummary { get; set; }

	[Required]
	[StringLength(300,ErrorMessage ="Instructions cannot be longer than 300 characters.")]
    public string Instructions { get; set; }

   

    //Workflow flags
    public bool IsReviewedByAdmin { get; set; } = false;
    public bool IsFinalized { get; set; } = false;

	public virtual ApplicationUser Doctor { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;
}
