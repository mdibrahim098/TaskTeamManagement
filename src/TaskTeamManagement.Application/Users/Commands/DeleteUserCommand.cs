using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;


namespace TaskTeamManagement.Application.Users.Commands
{
    public record DeleteUserCommand(Guid Id) : IRequest<bool>;

    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IAppDbContext _db;

        public DeleteUserCommandHandler(IAppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> Handle(DeleteUserCommand cmd, CancellationToken cancellationToken)
        {
            var entity = await _db.Users.FirstOrDefaultAsync(u => u.Id == cmd.Id, cancellationToken);
            if (entity == null) return false;
            _db.Users.Remove(entity);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
