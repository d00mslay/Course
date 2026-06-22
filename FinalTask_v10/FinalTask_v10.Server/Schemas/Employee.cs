namespace FinalTask_v10.Server.Schemas
{
    public class Employee
    {
        public int Id { get; set; }
        public string? FIO { get; set; }
        public ICollection<Plan> Plans { get; set; } = new List<Plan>();
    }
}
