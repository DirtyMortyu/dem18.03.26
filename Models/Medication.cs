namespace OceanZdrav.Models
{
    public class Medication
    {
        public int Id { get; set; }
        public string MedicationName { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public int StockQuantity { get; set; }
        public string? BatchNumber { get; set; }
        public int? SupplierId { get; set; }
        public int? DispensingStatusId { get; set; }
        public string? ImageFilename { get; set; }
        public string? QrCodePath { get; set; }
        public string? Instructions { get; set; }
        public bool? HasAnalog { get; set; }

        public virtual Supplier? Supplier { get; set; }
        public virtual DispensingStatus? DispensingStatus { get; set; }
        public virtual ICollection<PurchaseMedication> PurchaseMedications { get; set; } = new List<PurchaseMedication>();
        public virtual ICollection<PrescriptionMedication> PrescriptionMedications { get; set; } = new List<PrescriptionMedication>();
    }
}
