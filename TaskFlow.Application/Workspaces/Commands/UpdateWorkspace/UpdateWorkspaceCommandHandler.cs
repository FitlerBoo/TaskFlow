using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Exceptions;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Workspaces.Commands.UpdateWorkspace
{
    public class UpdateWorkspaceCommandHandler(IDbContext dbContext, ICurrentUserService currentUserService)
        : IRequestHandler<UpdateWorkspaceCommand>
    {
        private readonly IDbContext _dbContext = dbContext;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task Handle(UpdateWorkspaceCommand request, CancellationToken cancellationToken)
        {
            //TODO: Проверить авторизацию пользователя и является ли пользователем владельцем пространства
            var workspace = await _dbContext.Workspaces
                .FirstOrDefaultAsync(w => w.Id == request.WorkspaceId, cancellationToken)
                ?? throw new NotFoundException(nameof(Workspace), request.WorkspaceId);

            workspace.Name = request.Name;
            workspace.Description = request.Description;
            workspace.UpdatedAt = DateTime.Now;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
