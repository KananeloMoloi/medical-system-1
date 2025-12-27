using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Models;

public partial class PatientVisit
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("Patient")]
    public int PatientId { get; set; }
    public Guid DoctorId { get; set; }

    public DateTime VisitDate { get; set; }

    [Required]
    [StringLength(50,ErrorMessage ="Visit Type cannot exceed 50.")]
    public string VisitType { get; set; }

    

    [StringLength(100,ErrorMessage ="Notes characters cannot exeed 100.")]
    public string? Notes { get; set; }
    public bool? IsFollowUp { get; set; }

    public bool IsDeleted { get; set; } = true;

	public virtual ApplicationUser Doctor { get; set; } = null!;
    public virtual Patient Patient { get; set; } = null!;
    public virtual ICollection<PatientInstruction> PatientInstructions { get; set; } = new List<PatientInstruction>();
    public virtual ICollection<VisitProcedure> VisitProcedures { get; set; } = new List<VisitProcedure>();
}
