using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Application.Workspaces.Commands.DeleteWorkspace
{
    public record DeleteWorkspaceCommand(Guid WorkspaceId) : IRequest;
}
