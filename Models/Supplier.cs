namespace OceanZdrav.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string SupplierName { get; set; } = null!;
        public virtual ICollection<Medication> Medications { get; set; } = new List<Medication>();
    }
}
