using System.Numerics;

namespace FinalTask_v10.Server.Schemas
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string ProjectCode { get; set; } = null!;
        public bool IsActive { get; set; } = false;

        public Project Project { get; set; } = null!;
        public ICollection<Plan> Plans { get; set; } = new List<Plan>();
        public override string ToString()
        {
            return $"""
                -------
                Task
                Id: {Id}
                Title: {Title}
                ProjectCode: {ProjectCode}
                isActive: {IsActive}
                -------
                """;
        }
    }
}
