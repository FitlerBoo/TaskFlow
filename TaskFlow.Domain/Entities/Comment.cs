namespace TaskFlow.Domain.Entities
{
    public class Comment : Entity
    {
        public string Content { get; set; } = string.Empty;

        //Relationships
        public Guid TaskId { get; set; }
        public virtual TaskItem Task { get; set; } = null!;

        public Guid AuthorId { get; set; }
        public virtual User Author { get; set; } = null!;
    }
}