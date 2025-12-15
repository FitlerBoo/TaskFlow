using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TaskFlow.Application.Workspaces.Commands.CreateWorkspace
{
    public record CreateWorkspaceCommand : IRequest<Guid>
    {
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
    }
}
