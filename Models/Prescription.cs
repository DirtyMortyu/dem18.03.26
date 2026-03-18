namespace OceanZdrav.Models
{
    public class Prescription
    {
        public int Id { get; set; }
        public string PrescriptionNumber { get; set; } = null!;
        public int ClientId { get; set; }
        public DateOnly? ValidUntil { get; set; }
        public virtual Client Client { get; set; } = null!;
        public virtual ICollection<PrescriptionMedication> PrescriptionMedications { get; set; } = new List<PrescriptionMedication>();
        public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}
