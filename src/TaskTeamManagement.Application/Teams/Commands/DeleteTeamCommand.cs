using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;

namespace TaskTeamManagement.Application.Teams.Commands
{
    public record DeleteTeamCommand(Guid Id) : IRequest<bool>;

    public class DeleteTeamCommandHandler : IRequestHandler<DeleteTeamCommand, bool>
    {
        private readonly IAppDbContext _db;
        public DeleteTeamCommandHandler(IAppDbContext db) { _db = db; }

        public async Task<bool> Handle(DeleteTeamCommand cmd, CancellationToken cancellationToken)
        {
            var entity = await _db.Teams.FirstOrDefaultAsync(t => t.Id == cmd.Id, cancellationToken);
            if (entity == null) return false;
            _db.Teams.Remove(entity);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
