
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;

namespace TaskTeamManagement.Application.Users.Queries
{
    public record GetUsersQuery() : IRequest<IEnumerable<UserDto>>;

    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IEnumerable<UserDto>>
    {
        private readonly IAppDbContext _db;
        public GetUsersQueryHandler(IAppDbContext db) { _db = db; }

        public async Task<IEnumerable<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            return await _db.Users
                .AsNoTracking()
                .Select(u => new UserDto(u.Id, u.FullName, u.Email, u.Role))
                .ToListAsync(cancellationToken);
        }
    }
}
