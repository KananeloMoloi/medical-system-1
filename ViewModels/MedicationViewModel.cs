namespace WebApplicationMVC.ViewModels
{
    public class MedicationViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? DosageForm { get; set; } // e.g., "Tablet", "Syrup", "Injection"
        public int? Strength { get; set; } // e.g., "500mg", "10ml"
        public bool IsDiscontinued { get; set; } = false;

    }

    public class MedicationListViewModel
    {
        public List<MedicationViewModel> Items { get; set; } = new List<MedicationViewModel>();
    }

    public class MedicationCreateViewModel
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? DosageForm { get; set; } // e.g., "Tablet", "Syrup", "Injection"
        public int? Strength { get; set; } // e.g., "500mg", "10ml"
        public bool IsDiscontinued { get; set; } = false;
    }

    public class MedicationEditViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? DosageForm { get; set; } // e.g., "Tablet", "Syrup", "Injection"
        public int? Strength { get; set; } // e.g., "500mg", "10ml"
        public bool IsDiscontinued { get; set; } = false;
    }
}
