namespace OceanZdrav.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public DateOnly PurchaseDate { get; set; }
        public int? ClientId { get; set; }
        public int? PrescriptionId { get; set; }
        public virtual Client? Client { get; set; }
        public virtual Prescription? Prescription { get; set; }
        public virtual ICollection<PurchaseMedication> PurchaseMedications { get; set; } = new List<PurchaseMedication>();
    }
}
