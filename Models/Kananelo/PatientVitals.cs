using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationMVC.Models.Kananelo;

public class PatientVitals
{
    [Key]
    public int VitalsID { get; set; }
    //Patients Details like Firstname And lastname
    [Required]
    [ForeignKey("Patient")]
    public int PatientID { get; set; }
    //Person recording the patient vitals details
	[Required]
    [ForeignKey("ApplicationUser")]
	public Guid EmployeeID { get; set; }

	//Patients Temperature
	[Required]
    [Range(35,38,ErrorMessage ="Temperature must be between 35c and 38c")]
    public int Temperature { get; set; }

    // Patient's Heart Beat
    [Required]
    [Range(60,100,ErrorMessage ="Heart rate must be between 60 and 100 bpm")]
    public int HeartRate { get; set; }

    // Heart beats of the patient
    [Required]
    [Range(12,20,ErrorMessage ="Raspiratory rate must be between 12 and 20 breaths/minute")]
    public int RaspiratoryRate { get; set; }

    // Blood pressure Divided In its simplest form
    [Required]
    [Range(90,140, ErrorMessage = "Systolic Bp must be between 90 and 140 ")]
    public int SystolicBp { get; set; }

    [Required]
    [Range(60,90,ErrorMessage = "Diastolic Bp must be between 60 and 90")]
    public int DiastolicBp { get; set; }

    // Oxygen rotation in the body
    [Required]
    [Range(90,100,ErrorMessage = "OxygenSaturation must be atleast 90%")]
    public int OxygenSaturation { get; set; }

    // Patient rates the pain they are feeling out of 10
    [Required]
    [Range(0,10,ErrorMessage ="Pain Level must be between 0 and 10")]
    public int PainLevel { get; set; }

    // Sugar levels of a patient
    [Required]
    [Range(70,140,ErrorMessage = "Blood GlueCose must be between 70 and 140 mg/dL")]
    public int BloodGlueCose { get; set; }
    // Person Responsible for the taking of patients vitals( return Name)
    


    public virtual ApplicationUser ApplicationUser { get; set; } = null!;

	public virtual Patient Patient { get; set; } = null!;

    ////Test Role
    //public virtual ApplicationRole Role { get; set; } = null!;
}
