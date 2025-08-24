using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;
using TaskTeamManagement.Domain.Entities;

namespace TaskTeamManagement.Application.Teams.Commands
{
    public record CreateTeamCommand(CreateTeamRequest Request) : IRequest<TeamDto>;

    public class CreateTeamCommandHandler : IRequestHandler<CreateTeamCommand, TeamDto>
    {
        private readonly IAppDbContext _db;

        public CreateTeamCommandHandler(IAppDbContext db)
        {
            _db = db;
        }

        public async Task<TeamDto> Handle(CreateTeamCommand cmd, CancellationToken cancellationToken)
        {
            var entity = new Team { Name = cmd.Request.Name, Description = cmd.Request.Description };
            _db.Teams.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);
            return new TeamDto(entity.Id, entity.Name, entity.Description);
        }
    }
}
