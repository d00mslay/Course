namespace FinalTask_v10.Server.Schemas
{
    public class Plan
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public int EmployeeId { get; set; }

        public DateOnly CompletionDate { get; set; }
        public short TimeAmount { get; set; }

        public string Description { get; set; } = "Нет описания";
        public Employee Employee { get; set; } = null!;
        public Task Task { get; set; } = null!;

        public override string ToString()
        {
            return $"""
                -----------------------
                Plan (Проводка)
                Id: {Id}
                TaskId: {TaskId}
                EmployeeId: {EmployeeId}
                CompletionDate: {CompletionDate.ToString("dd-MM-yyyy")}
                TimeAmount: {TimeAmount}
                -----------------------
                """;
        }
    }
}
