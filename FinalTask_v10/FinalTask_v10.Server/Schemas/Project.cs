namespace FinalTask_v10.Server.Schemas
{
    public class Project
    {
        public string Code { get; set; } = null!;
        public string Title { get; set; } = null!;
        public bool IsActive { get; set; } = false;
        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}
