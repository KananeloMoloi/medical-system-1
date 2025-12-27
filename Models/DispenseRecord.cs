namespace WebApplicationMVC.Models
{
    public class DispenseRecord
    {
        public int Id { get; set; }

        public int PrescriptionItemId { get; set; }
        public PrescriptionItem PrescriptionItem { get; set; } = null!;

        public Guid DispensedById { get; set; }        
        public ApplicationUser DispensedBy { get; set; } = null!; 

        public DateTime DispensedDate { get; set; } = DateTime.Now;
        public int QuantityDispensed { get; set; }
    }
}
