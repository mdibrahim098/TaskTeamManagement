using Cqrs.Events;
using MediatR;
using TaskTeamManagement.Application.Abstractions;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;
using TaskTeamManagement.Domain.Entities;
using TaskTeamManagement.Application.Messaging;
using TaskStatus = TaskTeamManagement.Domain.Enums.TaskStatus;

namespace TaskTeamManagement.Application.Tasks.Commands
{
    public record CreateTaskCommand(CreateTaskRequest Request) : IRequest<TaskDto>;

    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUserService _currentUser;
        private readonly IEventPublisher _publisher;

        public CreateTaskCommandHandler(IAppDbContext db, ICurrentUserService currentUser, IEventPublisher publisher)
        {
            _db = db;
            _currentUser = currentUser;
            _publisher = publisher;
        }

        public async Task<TaskDto> Handle(CreateTaskCommand cmd, CancellationToken cancellationToken)
        {
            var creatorId = _currentUser.UserId;
            var entity = new TaskItem
            {
                Title = cmd.Request.Title,
                Description = cmd.Request.Description,
                AssignedToUserId = cmd.Request.AssignedToUserId,
                CreatedByUserId = creatorId,
                TeamId = cmd.Request.TeamId,
                DueDate = cmd.Request.DueDate,
                Status = TaskStatus.Todo
            };

            _db.Tasks.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);

            await _publisher.PublishAsync("task.events",
                new { EventType = "TaskCreated", TaskId = entity.Id, Title = entity.Title, AssignedToUserId = entity.AssignedToUserId, TeamId = entity.TeamId });

            return new TaskDto(entity.Id, entity.Title, entity.Description, entity.Status, entity.AssignedToUserId, entity.CreatedByUserId, entity.TeamId, entity.DueDate);
        }
    }
}
