namespace OceanZdrav.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public int PositionId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public virtual Position Position { get; set; } = null!;
    }
}
