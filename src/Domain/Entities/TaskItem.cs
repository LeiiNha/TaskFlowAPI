namespace TaskFlowAPI.src.Domain.Entities
{
    public class TaskItem
    {
        public Guid ID {  get; set; }
        public string Title { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
