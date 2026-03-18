namespace OceanZdrav.Models
{
    public class PurchaseMedication
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public int MedicationId { get; set; }
        public int Quantity { get; set; }
        public virtual Purchase Purchase { get; set; } = null!;
        public virtual Medication Medication { get; set; } = null!;
    }
}
