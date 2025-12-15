using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Exceptions;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Workspaces.Commands.CreateWorkspace
{
    public class CreateWorkspaceCommandHandler(IDbContext context, ICurrentUserService currentUserService)
        : IRequestHandler<CreateWorkspaceCommand, Guid>
    {
        private readonly IDbContext _context = context;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<Guid> Handle(CreateWorkspaceCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId
                ?? throw new UnauthorizedAccessException("Пользователь не авторизован");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
                ?? throw new NotFoundException($"Пользователь с ID {userId} не найден");

            var workspace = new Workspace()
            {
                Name = request.Name,
                Description = request.Description ?? string.Empty,
                Owner = user,
                OwnerId = userId,
            };

            workspace.WorkspaceMembers.Add(user);
            await _context.Workspaces.AddAsync(workspace, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return workspace.Id;
        }
    }
}
