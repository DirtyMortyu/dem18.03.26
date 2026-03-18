namespace OceanZdrav.Models
{
    public class DiscountCard
    {
        public int Id { get; set; }
        public decimal DiscountPercentage { get; set; }
        public virtual ICollection<Client> Clients { get; set; } = new List<Client>();
    }
}
