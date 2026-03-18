namespace OceanZdrav.Models
{
    public class Position
    {
        public int Id { get; set; }
        public string PositionName { get; set; } = null!;
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
