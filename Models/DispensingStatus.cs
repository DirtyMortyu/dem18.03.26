namespace OceanZdrav.Models
{
    public class DispensingStatus
    {
        public int Id { get; set; }
        public string StatusName { get; set; } = null!;
        public virtual ICollection<Medication> Medications { get; set; } = new List<Medication>();
    }
}
