using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Domain.Entities
{
    public class Project : Entity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Relationships
        public Guid WorkspaceId { get; set; }
        public virtual Workspace Workspace { get; set; } = null!;

        public Guid OwnerId { get; set; }
        public virtual User Owner { get; set; } = null!;

        public virtual ICollection<TaskItem> Tasks { get; set; } = [];
        public virtual ICollection<User> ProjectMembers { get; set; } = [];
    }
}
