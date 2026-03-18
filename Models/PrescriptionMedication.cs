namespace OceanZdrav.Models
{
    public class PrescriptionMedication
    {
        public int PrescriptionId { get; set; }
        public int MedicationId { get; set; }
        public virtual Prescription Prescription { get; set; } = null!;
        public virtual Medication Medication { get; set; } = null!;
    }
}
