using MediatR;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;
using TaskTeamManagement.Domain.Entities;


namespace TaskTeamManagement.Application.Users.Commands
{
    public record CreateUserCommand(CreateUserRequest Request) : IRequest<UserDto>;

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IAppDbContext _db; 
        private readonly IPasswordHasher _hasher;

        public CreateUserCommandHandler(IAppDbContext db, IPasswordHasher hasher)
        {
            _db = db;
            _hasher = hasher;
        }


        public async Task<UserDto> Handle(CreateUserCommand cmd, CancellationToken cancellationToken)
        {
            var entity = new User
            {
                FullName = cmd.Request.FullName,
                Email = cmd.Request.Email,
                Role = cmd.Request.Role,
                PasswordHash = _hasher.Hash(cmd.Request.Password)
            };
            _db.Users.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);
            return new UserDto(entity.Id, entity.FullName, entity.Email, entity.Role);
        }
    }
}
