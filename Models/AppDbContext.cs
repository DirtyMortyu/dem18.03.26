using Microsoft.EntityFrameworkCore;

namespace OceanZdrav.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Position> Positions { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<DispensingStatus> DispensingStatuses { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<DiscountCard> DiscountCards { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionMedication> PrescriptionMedications { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseMedication> PurchaseMedications { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "server=91.222.238.6;username=rover_user;password=root123;database=dem17.03.26;";
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Position>(entity =>
            {
                entity.ToTable("positions");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.PositionName).HasColumnName("position_name");
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("employees");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FullName).HasColumnName("full_name");
                entity.Property(e => e.PositionId).HasColumnName("position_id");
                entity.Property(e => e.Phone).HasColumnName("phone");
                entity.Property(e => e.Email).HasColumnName("email");
                entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
                entity.HasOne(e => e.Position).WithMany(p => p.Employees).HasForeignKey(e => e.PositionId);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("suppliers");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.SupplierName).HasColumnName("supplier_name");
            });

            modelBuilder.Entity<DispensingStatus>(entity =>
            {
                entity.ToTable("dispensing_statuses");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.StatusName).HasColumnName("status_name");
            });

            modelBuilder.Entity<Medication>(entity =>
            {
                entity.ToTable("medications");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.MedicationName).HasColumnName("medication_name");
                entity.Property(e => e.Price).HasColumnName("price");
                entity.Property(e => e.DiscountPercent).HasColumnName("discount_percent");
                entity.Property(e => e.StockQuantity).HasColumnName("stock_quantity");
                entity.Property(e => e.BatchNumber).HasColumnName("batch_number");
                entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
                entity.Property(e => e.DispensingStatusId).HasColumnName("dispensing_status_id");
                entity.Property(e => e.ImageFilename).HasColumnName("image_filename");
                entity.Property(e => e.QrCodePath).HasColumnName("qr_code_path");
                entity.Property(e => e.Instructions).HasColumnName("instructions");
                entity.Property(e => e.HasAnalog).HasColumnName("has_analog");
                entity.HasOne(e => e.Supplier).WithMany(s => s.Medications).HasForeignKey(e => e.SupplierId);
                entity.HasOne(e => e.DispensingStatus).WithMany(d => d.Medications).HasForeignKey(e => e.DispensingStatusId);
            });

            modelBuilder.Entity<DiscountCard>(entity =>
            {
                entity.ToTable("discount_cards");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.DiscountPercentage).HasColumnName("discount_percentage");
            });

            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("clients");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FullName).HasColumnName("full_name");
                entity.Property(e => e.Phone).HasColumnName("phone");
                entity.Property(e => e.Email).HasColumnName("email");
                entity.Property(e => e.DiscountCardId).HasColumnName("discount_card_id");
                entity.HasOne(e => e.DiscountCard).WithMany(d => d.Clients).HasForeignKey(e => e.DiscountCardId);
            });

            modelBuilder.Entity<Prescription>(entity =>
            {
                entity.ToTable("prescriptions");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.PrescriptionNumber).HasColumnName("prescription_number");
                entity.Property(e => e.ClientId).HasColumnName("client_id");
                entity.Property(e => e.ValidUntil).HasColumnName("valid_until");
                entity.HasOne(e => e.Client).WithMany(c => c.Prescriptions).HasForeignKey(e => e.ClientId);
            });

            modelBuilder.Entity<PrescriptionMedication>(entity =>
            {
                entity.ToTable("prescription_medications");
                entity.HasKey(e => new { e.PrescriptionId, e.MedicationId });
                entity.Property(e => e.PrescriptionId).HasColumnName("prescription_id");
                entity.Property(e => e.MedicationId).HasColumnName("medication_id");
                entity.HasOne(e => e.Prescription).WithMany(p => p.PrescriptionMedications).HasForeignKey(e => e.PrescriptionId);
                entity.HasOne(e => e.Medication).WithMany(m => m.PrescriptionMedications).HasForeignKey(e => e.MedicationId);
            });

            modelBuilder.Entity<Purchase>(entity =>
            {
                entity.ToTable("purchases");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.PurchaseDate).HasColumnName("purchase_date");
                entity.Property(e => e.ClientId).HasColumnName("client_id");
                entity.Property(e => e.PrescriptionId).HasColumnName("prescription_id");
                entity.HasOne(e => e.Client).WithMany(c => c.Purchases).HasForeignKey(e => e.ClientId);
                entity.HasOne(e => e.Prescription).WithMany(p => p.Purchases).HasForeignKey(e => e.PrescriptionId);
            });

            modelBuilder.Entity<PurchaseMedication>(entity =>
            {
                entity.ToTable("purchase_medications");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.PurchaseId).HasColumnName("purchase_id");
                entity.Property(e => e.MedicationId).HasColumnName("medication_id");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.HasOne(e => e.Purchase).WithMany(p => p.PurchaseMedications).HasForeignKey(e => e.PurchaseId);
                entity.HasOne(e => e.Medication).WithMany(m => m.PurchaseMedications).HasForeignKey(e => e.MedicationId);
            });
        }
    }
}
