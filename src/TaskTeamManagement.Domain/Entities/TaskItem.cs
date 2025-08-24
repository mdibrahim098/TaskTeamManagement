using TaskTeamManagement.Domain.Common;

namespace TaskTeamManagement.Domain.Entities
{
    public class TaskItem : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskTeamManagement.Domain.Enums.TaskStatus Status { get; set; } = TaskTeamManagement.Domain.Enums.TaskStatus.Todo;
        public Guid? AssignedToUserId { get; set; }
        public User? AssignedToUser { get; set; }
        public Guid CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }
        public Guid TeamId { get; set; }
        public Team? Team { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
