
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.DTOs;
using TaskTeamManagement.Application.Abstractions;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.Messaging;


namespace TaskTeamManagement.Application.Tasks.Commands
{
    public record UpdateTaskCommand(Guid Id, UpdateTaskRequest Request) : IRequest<TaskDto>;

    public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, TaskDto>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUserService _currentUser;
        private readonly IEventPublisher _publisher;

        public UpdateTaskCommandHandler(IAppDbContext db, ICurrentUserService currentUser, IEventPublisher publisher)
        {
            _db = db;
            _currentUser = currentUser;
            _publisher = publisher;
        }

        public async Task<TaskDto> Handle(UpdateTaskCommand cmd, CancellationToken cancellationToken)
        {
            var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == cmd.Id, cancellationToken);
            if (entity == null) throw new Exception("Task not found");

            // Permissions will be enforced at controller level; here we just update
            entity.Title = cmd.Request.Title;
            entity.Description = cmd.Request.Description;
            entity.Status = cmd.Request.Status;
            entity.AssignedToUserId = cmd.Request.AssignedToUserId;
            entity.TeamId = cmd.Request.TeamId;
            entity.DueDate = cmd.Request.DueDate;
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);

            await _publisher.PublishAsync("task.events",
                new { EventType = "TaskUpdated", TaskId = entity.Id, Status = entity.Status.ToString(), AssignedToUserId = entity.AssignedToUserId });

            return new TaskDto(entity.Id, entity.Title, entity.Description, entity.Status, entity.AssignedToUserId, entity.CreatedByUserId, entity.TeamId, entity.DueDate);
        }
    }
}
