using FluentValidation;
using TaskTeamManagement.Application.DTOs;

namespace TaskTeamManagement.Application.Validation
{
    public class CreateTeamRequestValidator : AbstractValidator<CreateTeamRequest>
    {
        public CreateTeamRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        }
    }
}
