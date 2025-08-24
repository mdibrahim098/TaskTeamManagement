using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;


namespace TaskTeamManagement.Application.Teams.Commands
{
    public record UpdateTeamCommand(Guid Id, UpdateTeamRequest Request) : IRequest<TeamDto>;

    public class UpdateTeamCommandHandler : IRequestHandler<UpdateTeamCommand, TeamDto>
    {
        private readonly IAppDbContext _db;
        public UpdateTeamCommandHandler(IAppDbContext db) { _db = db; }

        public async Task<TeamDto> Handle(UpdateTeamCommand cmd, CancellationToken cancellationToken)
        {
            var entity = await _db.Teams.FirstOrDefaultAsync(t => t.Id == cmd.Id, cancellationToken);
            if (entity == null) throw new Exception("Team not found");
            entity.Name = cmd.Request.Name;
            entity.Description = cmd.Request.Description;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
            return new TeamDto(entity.Id, entity.Name, entity.Description);
        }
    }
}
