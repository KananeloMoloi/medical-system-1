using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Models;

public partial class VisitProcedure
{
    [Key]
    public int Id { get; set; }
    [ForeignKey("PatientVisit")]
    public int VisitId { get; set; }
	[Required]
	[StringLength(80,ErrorMessage ="Procedural Name characteres should not exceed 80.")]
	public string ProceduralName { get; set; }
	public string? CustomProcedureName { get; set; }
	
	public string? Details { get; set; }
    public bool IsDeleted { get; set; } = true;
	public DateTime? TimePerformed { get; set; }

    public virtual PatientVisit Visit { get; set; } = null!;

	public Guid? ApplicationUserId { get; set; }

	[ForeignKey("ApplicationUserId")]
	public virtual ApplicationUser? User { get; set; }
}
