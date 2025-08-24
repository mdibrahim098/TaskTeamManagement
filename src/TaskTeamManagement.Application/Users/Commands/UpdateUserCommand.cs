
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;


namespace TaskTeamManagement.Application.Users.Commands
{
    public record UpdateUserCommand(Guid Id, UpdateUserRequest Request) : IRequest<UserDto>;

    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly IAppDbContext _db;

        public UpdateUserCommandHandler(IAppDbContext db)
        {
            _db = db;
        }

        public async Task<UserDto> Handle(UpdateUserCommand cmd, CancellationToken cancellationToken)
        {
            var entity = await _db.Users.FirstOrDefaultAsync(u => u.Id == cmd.Id, cancellationToken);
            if (entity == null) throw new Exception("User not found");

            entity.FullName = cmd.Request.FullName;
            entity.Email = cmd.Request.Email;
            entity.Role = cmd.Request.Role;
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);
            return new UserDto(entity.Id, entity.FullName, entity.Email, entity.Role);
        }
    }
}
