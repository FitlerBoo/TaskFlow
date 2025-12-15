using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Exceptions;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Workspaces.Commands.DeleteWorkspace
{
    public class DeleteWorkspaceCommandHandler(IDbContext dbContext, ICurrentUserService currentUserService)
        : IRequestHandler<DeleteWorkspaceCommand>
    {
        private readonly IDbContext _dbContext = dbContext;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task Handle(
            DeleteWorkspaceCommand request,
            CancellationToken cancellationToken)
        {
            var workspace = await _dbContext.Workspaces
                .Include(w => w.Projects)
                .FirstOrDefaultAsync(w => w.Id == request.WorkspaceId, cancellationToken)
                ?? throw new NotFoundException(nameof(Workspace), request.WorkspaceId);

            _dbContext.Workspaces.Remove(workspace);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
