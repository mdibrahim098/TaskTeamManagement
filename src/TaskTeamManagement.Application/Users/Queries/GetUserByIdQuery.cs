using System;

using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;


namespace TaskTeamManagement.Application.Users.Queries
{
    public record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;

    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        private readonly IAppDbContext _db;
        public GetUserByIdQueryHandler(IAppDbContext db) { _db = db; }

        public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var u = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (u == null) return null;
            return new UserDto(u.Id, u.FullName, u.Email, u.Role);
        }
    }
}
