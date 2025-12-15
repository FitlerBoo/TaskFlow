using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities
{
    public class TaskItem : Entity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public TaskItemStatus Status { get; set; } = TaskItemStatus.Backlog;
        public DateTime? DueDate { get; set; }

        //Relationships
        public Guid ProjectId { get; set; }
        public virtual Project Project { get; set; } = null!;

        public Guid CreatedById { get; set; }
        public virtual User CreatedBy { get; set; } = null!;

        public Guid? AssignedById { get; set; }
        public virtual User? AssignedTo { get; set; }

        public virtual ICollection<Comment> Comments { get; set; } = [];

    }
}