using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Application.Workspaces.Commands.UpdateWorkspace
{
    public class UpdateWorkspaceCommandValidator : AbstractValidator<UpdateWorkspaceCommand>
    {
        public UpdateWorkspaceCommandValidator()
        {
            RuleFor(u => u.WorkspaceId)
                .NotEmpty();
            RuleFor(u => u.Name)
                .NotEmpty().WithMessage("Требуется задать имя")
                .MaximumLength(100).WithMessage("Максимальная длина имени 100 символов");
            RuleFor(u => u.Description)
                .MaximumLength(500).WithMessage("Максимальная длина строки 500 символов");
        }
    }
}
