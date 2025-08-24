using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;

namespace TaskTeamManagement.Application.Tasks.Commands
{
    public record DeleteTaskCommand(Guid Id) : IRequest<bool>;

    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, bool>
    {
        private readonly IAppDbContext _db;

        public DeleteTaskCommandHandler(IAppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> Handle(DeleteTaskCommand cmd, CancellationToken cancellationToken)
        {
            var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == cmd.Id, cancellationToken);
            if (entity == null) return false;
            _db.Tasks.Remove(entity);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
