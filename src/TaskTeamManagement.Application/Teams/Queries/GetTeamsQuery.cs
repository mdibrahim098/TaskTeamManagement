
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;


namespace TaskTeamManagement.Application.Teams.Queries
{
    public record GetTeamsQuery() : IRequest<IEnumerable<TeamDto>>;

    public class GetTeamsQueryHandler : IRequestHandler<GetTeamsQuery, IEnumerable<TeamDto>>
    {
        private readonly IAppDbContext _db;
        public GetTeamsQueryHandler(IAppDbContext db) { _db = db; }

        public async Task<IEnumerable<TeamDto>> Handle(GetTeamsQuery request, CancellationToken cancellationToken)
        {
            return await _db.Teams.AsNoTracking()
                .Select(t => new TeamDto(t.Id, t.Name, t.Description))
                .ToListAsync(cancellationToken);
        }
    }
}
