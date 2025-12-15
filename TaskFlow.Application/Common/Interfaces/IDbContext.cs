using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Common.Interfaces
{
    public interface IDbContext
    {
        DbSet<User> Users { get; }
        DbSet<Workspace> Workspaces { get; }
        DbSet<Project> Projects { get; }
        DbSet<TaskItem> Tasks { get; }
        DbSet<Comment> Comments { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
