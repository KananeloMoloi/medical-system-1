using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC.Models;
using WebApplicationMVC.Models.Kananelo;

namespace WebApplicationMVC.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Address> Addresses { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Ward> Ward { get; set; }
        public DbSet<WardConsumable> WardConsumable { get; set; }
        public DbSet<Bed> Beds { get; set; }
        public DbSet<StockAlert> StockAlerts { get; set; }

        public DbSet<Consumable> Consumable { get; set; }
        public DbSet<Medication> Medication { get; set; }
        public DbSet<MedicalHistory> MedicalHistory { get; set; }

        public DbSet<Prescription> Prescription { get; set; }
        public DbSet<PrescriptionItem> PrescriptionItem { get; set; }

        public DbSet<StockRequest> StockRequest { get; set; }
        public DbSet<StockRequestItem> StockRequestItem { get; set; }

        public DbSet<StockTake> StockItem { get; set; }
        public DbSet<StockTransaction> StockTransaction { get; set; }
        public DbSet<DispenseRecord> DispenseRecord { get; set; }
        public DbSet<PatientVisit> PatientVisit { get; set; }
        public DbSet<PatientInstruction> PatientInstruction { get; set; }
        public DbSet<VisitProcedure> VisitProcedure { get; set; }
        public DbSet<PatientMovement> PatientMovement { get; set; }
        public DbSet<VisitSchedule> VisitSchedule { get; set; }
        public DbSet<Bed> Bed { get; set; }
        public DbSet<InventoryItem> Inventory { get; set; }
        public DbSet<SupplierOrder> SupplierOrders { get; set; }
        public DbSet<DischargeInstruction> DischargeInstruction { get; set; }
        public DbSet<WardMedication> WardMedication { get; set; }

        public DbSet<CalenderNotifications> CalenderNotifications { get; set; }

		//Kananelo
		public DbSet<PatientVitals> PatientVitals { get; set; }
		public DbSet<AdministerMedication> AdministerMedications { get; set; }
		public DbSet<MedicineSchedule> MedicineSchedules { get; set; }
		public DbSet<TreatPatient> TreatPatients { get; set; }
		public DbSet<MedicationTime> MedicationTime { get; set; }
        public DbSet<DoctorNotifications> AskForAssistance { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>().ToTable("Users");
            modelBuilder.Entity<ApplicationRole>().ToTable("Roles");
            modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
            modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
            modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
            modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
            modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");

            // Seed initial roles using HasData
            var adminRoleId = Guid.Parse("c8d89a25-4b96-4f20-9d79-7f8a54c5213d");
            var userRoleId = Guid.Parse("b92f0a3e-573b-4b12-8db1-2ccf6d58a34a");
            var managerRoleId = Guid.Parse("d7f4a42e-1c1b-4c9f-8a50-55f6b234e8e2");
            var guestRoleId = Guid.Parse("f2e6b8a1-9d43-4a7c-9f32-71d7c5dbe9f0");
            modelBuilder.Entity<ApplicationRole>().HasData(
                new ApplicationRole { Id = adminRoleId, Name = "Admin", NormalizedName = "ADMIN", Description = "Administrator role with full permissions.", IsActive = true, CreatedOn = new DateTime(2025, 8, 4), ModifiedOn = new DateTime(2025, 8, 4) },
                new ApplicationRole { Id = userRoleId, Name = "User", NormalizedName = "USER", Description = "Standard user role.", IsActive = true, CreatedOn = new DateTime(2025, 8, 4), ModifiedOn = new DateTime(2025, 8, 4) },
                new ApplicationRole { Id = managerRoleId, Name = "Manager", NormalizedName = "MANAGER", Description = "Manager role with moderate permissions.", IsActive = true, CreatedOn = new DateTime(2025, 8, 4), ModifiedOn = new DateTime(2025, 8, 4) },
                new ApplicationRole { Id = guestRoleId, Name = "Guest", NormalizedName = "GUEST", Description = "Guest role with limited access.", IsActive = true, CreatedOn = new DateTime(2025, 8, 4), ModifiedOn = new DateTime(2025, 8, 4) }
            );

            //modelBuilder.Entity<WardConsumable>()
            //    .HasKey(wc => new { wc.WardId, wc.ConsumableId });

            // ─── WardConsumable Relationships ──────────────────────────────────────────────
            modelBuilder.Entity<WardConsumable>()
                .HasOne(wc => wc.Ward)
                .WithMany(w => w.Consumables)
                .HasForeignKey(wc => wc.WardId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WardConsumable>()
                .HasOne(wc => wc.Consumable)
                .WithMany(c => c.WardConsumables)
                .HasForeignKey(wc => wc.ConsumableId)
                .OnDelete(DeleteBehavior.Restrict);

            // ─── Ward - Patient (1:many) ────────────────────────────────────────────────────
            modelBuilder.Entity<Ward>()
                .HasMany(w => w.Patients)
                .WithOne(p => p.Ward)
                .HasForeignKey(p => p.WardId)
                .OnDelete(DeleteBehavior.SetNull);

            // ─── StockAlert Relationships ──────────────────────────────────────────────────
            modelBuilder.Entity<StockAlert>()
                .HasOne(sa => sa.InventoryItem)
                .WithMany()
                .HasForeignKey(sa => sa.InventoryItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StockAlert>()
                .HasOne(sa => sa.WardConsumable)
                .WithMany(wc => wc.StockAlerts)
                .HasForeignKey(sa => sa.WardConsumableId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockAlert>()
                .HasOne(sa => sa.WardMedication)
                .WithMany(wm => wm.StockAlerts)
                .HasForeignKey(sa => sa.WardMedicationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);



            // ─── StockTake Relationships ───────────────────────────────────────────────────
            modelBuilder.Entity<StockTake>()
                .HasOne(st => st.InventoryItem)
                .WithMany()
                .HasForeignKey(st => st.InventoryItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StockTake>()
                .HasOne(st => st.WardConsumable)
                .WithMany(wc => wc.StockTake)
                .HasForeignKey(st => st.WardConsumableId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockTake>()
                .HasOne(st => st.WardMedication)
                .WithMany(wm => wm.StockTakes)
                .HasForeignKey(st => st.WardMedicationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockTake>()
                .HasOne(st => st.PerformedBy)
                .WithMany()
                .HasForeignKey(st => st.PerformedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockTake>()
                .HasMany(st => st.StockTransactions)
                .WithOne(tx => tx.StockItem)
                .HasForeignKey(tx => tx.StockItemId);

            // ─── StockRequest Relationships ────────────────────────────────────────────────
            modelBuilder.Entity<StockRequest>()
                .HasOne(sr => sr.RequestedBy)
                .WithMany()
                .HasForeignKey(sr => sr.RequestedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockRequest>()
                .HasOne(sr => sr.ProcessedBy)
                .WithMany()
                .HasForeignKey(sr => sr.ProcessedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockRequest>()
                .HasMany(sr => sr.Items)
                .WithOne(sri => sri.StockRequest)
                .HasForeignKey(sri => sri.StockRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // ─── StockRequestItem Relationships ────────────────────────────────────────────
            // Note: StockRequestItem can reference EITHER WardConsumable OR WardMedication, not both
            modelBuilder.Entity<StockRequestItem>()
                .HasOne(sri => sri.WardConsumable)
                .WithMany(wc => wc.StockRequestItems)
                .HasForeignKey(sri => sri.WardConsumableId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockRequestItem>()
                .HasOne(sri => sri.WardMedication)
                .WithMany(wm => wm.StockRequestItems)
                .HasForeignKey(sri => sri.WardMedicationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockRequestItem>()
                .HasOne(sri => sri.StockRequest)
                .WithMany(sr => sr.Items)
                .HasForeignKey(sri => sri.StockRequestId)
                .OnDelete(DeleteBehavior.Cascade);



            // Employee - StockRequest (RequestedBy) (1:many)
            modelBuilder.Entity<ApplicationUser>()
                .HasMany(emp => emp.StockRequestsMade)
                .WithOne(sr => sr.RequestedBy)
                .HasForeignKey(sr => sr.RequestedById);

            // Employee - StockRequest (ProcessedBy) (1:many, optional)
            modelBuilder.Entity<ApplicationUser>()
                .HasMany(emp => emp.StockRequestsProcessed)
                .WithOne(sr => sr.ProcessedBy)
                .HasForeignKey(sr => sr.ProcessedById)
                .IsRequired(false);

            // Prescription - Patient (many:1)
            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.Patient)
                .WithMany(pat => pat.Prescriptions)
                .HasForeignKey(p => p.PatientId);

            // Prescription - Doctor (Employee) (many:1)
            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.Doctor)
                .WithMany(emp => emp.Prescriptions)
                .HasForeignKey(p => p.DoctorId);

            // Prescription - PrescriptionItems (1:many)
            modelBuilder.Entity<Prescription>()
                .HasMany(p => p.Items)
                .WithOne(pi => pi.Prescription)
                .HasForeignKey(pi => pi.PrescriptionId);

            // Medication - PrescriptionItems (1:many)
            modelBuilder.Entity<WardMedication>()
                .HasMany(med => med.PrescriptionItems)
                .WithOne(pi => pi.WardMedication)
                .HasForeignKey(pi => pi.WardMedicationId);

            // Employee - DispenseRecords (1:many)
            modelBuilder.Entity<ApplicationUser>()
                .HasMany(emp => emp.DispenseRecords)
                .WithOne(dr => dr.DispensedBy)
                .HasForeignKey(dr => dr.DispensedById);

            // PrescriptionItem - DispenseRecords (1:many)
            modelBuilder.Entity<PrescriptionItem>()
                .HasMany(pi => pi.DispenseRecords)
                .WithOne(dr => dr.PrescriptionItem)
                .HasForeignKey(dr => dr.PrescriptionItemId);

			//Kananelo modelbuilder
			//Aminister medication
			modelBuilder.Entity<AdministerMedication>()
				.HasOne(p => p.Patient)
				.WithMany(a => a.AdministerMedications)
				.HasForeignKey(p => p.PatientId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<AdministerMedication>()
				.HasOne(e => e.ApplicationUser)
				.WithMany(a => a.AdministerMedications)
				.HasForeignKey(e => e.EmployeeID)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<AdministerMedication>()
				.HasOne(m => m.Medication)
				.WithMany(a => a.AdministerMedications)
				.HasForeignKey(m => m.MedicationId)
				.OnDelete(DeleteBehavior.Restrict);

			//////Test Roles
			//modelBuilder.Entity<AdministerMedication>()
			//	.HasOne(r => r.Role)
			//	.WithMany(s => s.AdministerMedications)
			//	.HasForeignKey(r => r.RoleId)
			//	.OnDelete(DeleteBehavior.Restrict);

			//PAtient vitals
			modelBuilder.Entity<PatientVitals>()
				.HasOne(p => p.Patient)
				.WithMany(pv => pv.PatientVitals)
				.HasForeignKey(p => p.PatientID)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<PatientVitals>()
				.HasOne(a => a.ApplicationUser)
				.WithMany(p => p.PatientVitals)
				.HasForeignKey(a => a.EmployeeID)
				.OnDelete(DeleteBehavior.Restrict);

			//////Test Roles
			//modelBuilder.Entity<PatientVitals>()
			//	.HasOne(r => r.Role)
			//	.WithMany(s => s.PatientVitals)
			//	.HasForeignKey(r => r.RoleId)
			//	.OnDelete(DeleteBehavior.Restrict);

			//Treat Patient
			modelBuilder.Entity<TreatPatient>()
				.HasOne(p => p.Patient)
				.WithMany(t => t.TreatPatients)
				.HasForeignKey(p => p.PatienId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<TreatPatient>()
				.HasOne(a => a.ApplicationUser)
				.WithMany(t => t.TreatPatients)
				.HasForeignKey(e => e.EmployeeID)
				.OnDelete(DeleteBehavior.Cascade);
			//////Test Roles
			//modelBuilder.Entity<TreatPatient>()
			//	.HasOne(r => r.Role)
			//	.WithMany(s => s.TreatPatients)
			//	.HasForeignKey(r => r.RoleId)
			//	.OnDelete(DeleteBehavior.Restrict);

			//Medicine Schedule
			modelBuilder.Entity<MedicineSchedule>()
				.HasOne(p => p.Patient)
				.WithMany(s => s.MedicineSchedules)
				.HasForeignKey(p => p.PatientId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<MedicineSchedule>()
				.HasOne(a => a.ApplicationUser)
				.WithMany(s => s.MedicineSchedules)
				.HasForeignKey(e => e.EmployeeID)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<MedicineSchedule>()
				.HasOne(i => i.PatientInstruction)
				.WithMany(s => s.MedicineSchedules)
				.HasForeignKey(i => i.InstructionID)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<MedicineSchedule>()
				.HasOne(pi => pi.PrescriptionItem)
				.WithMany(s => s.MedicineSchedules)
				.HasForeignKey(pi => pi.PrescriptionId)
				.OnDelete(DeleteBehavior.Cascade);
            //////Test Roles
            //modelBuilder.Entity<MedicineSchedule>()
            //    .HasOne(r => r.Role)
            //    .WithMany(s => s.MedicineSchedules)
            //    .HasForeignKey(r => r.RoleId)
            //    .OnDelete(DeleteBehavior.Restrict);


            //Medication times
            modelBuilder.Entity<MedicationTime>()
				 .HasOne(a => a.ApplicationUser)
				 .WithMany(m => m.MedicationTimes)
				 .HasForeignKey(e => e.EmployeeID)
				 .OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<MedicationTime>()
				 .HasOne(p => p.Patient)
				 .WithMany(m => m.MedicationTimes)
				 .HasForeignKey(p => p.PatientID)
				 .OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<MedicationTime>()
				 .HasOne(w => w.Ward)
				 .WithMany(m => m.MedicationTimes)
				 .HasForeignKey(w => w.WardId)
				 .OnDelete(DeleteBehavior.Restrict);
			//////Test Roles
			//modelBuilder.Entity<MedicationTime>()
			//	.HasOne(r => r.Role)
			//	.WithMany(s => s.MedicationTimes)
			//	.HasForeignKey(r => r.RoleId)
			//	.OnDelete(DeleteBehavior.Restrict);

            //Ask For Doctors Assistance
            modelBuilder.Entity<DoctorNotifications>()
                .HasOne(p => p.Patient)
                .WithMany(dn => dn.DoctorNotifications)
                .HasForeignKey(p => p.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<DoctorNotifications>()
				.HasOne(w=> w.Ward)
				.WithMany(dn => dn.DoctorNotifications)
				.HasForeignKey(w=> w.WardId)
				.OnDelete(DeleteBehavior.Restrict);

			//modelBuilder.Entity<DoctorNotifications>()
			//	.HasOne(r => r.Role)
			//	.WithMany(n=> n.DoctorNotifications)
			//	.HasForeignKey(r => r.RolesId)
			//	.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<DoctorNotifications>()
				.HasOne(a=> a.ApplicationUser)
				.WithMany(dn => dn.DoctorNotifications)
				.HasForeignKey(a=> a.EmployeeID)
				.OnDelete(DeleteBehavior.Cascade);

            // VISIT SCHEDULEs
            modelBuilder.Entity<VisitSchedule>()
                .HasOne(p => p.Patient)
                .WithMany(vs => vs.VisitSchedules)
                .HasForeignKey(p => p.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VisitSchedule>()
                .HasOne(a=> a.Doctor)
                .WithMany(v=> v.VisitSchedules)
                .HasForeignKey(a=> a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);


            // Disable cascade delete on all relationships to avoid cycles
            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes()
                         .SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

    }
}
