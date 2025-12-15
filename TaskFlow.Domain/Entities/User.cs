using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Domain.Entities
{
    public class User : Entity
    {
        public string UserName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public virtual ICollection<Project> OwnedProjects { get; set; } = [];
        public virtual ICollection<Project> MemberProjects { get; set; } = [];

        public virtual ICollection<Workspace> OwnedWorkspaces { get; set; } = [];
        public virtual ICollection<Workspace> MemberWorkspaces { get; set; } = [];

        public virtual ICollection<TaskItem> CreatedTasks { get; set; } = [];
        public virtual ICollection<TaskItem> AssignedTasks { get; set; } = [];
        public virtual ICollection<Comment> Comments { get; set; } = [];
    }
}
