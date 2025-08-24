using FluentValidation;
using TaskTeamManagement.Application.DTOs;

namespace TaskTeamManagement.Application.Validation
{
    public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
    {
        public CreateTaskRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.TeamId).NotEmpty();
        }
    }
}
