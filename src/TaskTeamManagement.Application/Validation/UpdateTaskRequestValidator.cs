using FluentValidation;
using TaskTeamManagement.Application.DTOs;

namespace TaskTeamManagement.Application.Validation
{
    public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
    {
        public UpdateTaskRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.TeamId).NotEmpty();
        }
    }
}
