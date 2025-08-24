using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TaskTeamManagement.Api.SignalR;
using TaskTeamManagement.Application.DTOs;
using TaskTeamManagement.Application.Tasks.Commands;
using TaskTeamManagement.Application.Tasks.Queries;
using TaskTeamManagement.Domain.Enums;
using TaskStatus = TaskTeamManagement.Domain.Enums.TaskStatus;

namespace TaskTeamManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IHubContext<NotificationsHub> _hub;

        public TasksController(IMediator mediator, IHubContext<NotificationsHub> hub)
        {
            _mediator = mediator;
            _hub = hub;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] TaskStatus? status, [FromQuery] Guid? assignedToUserId, [FromQuery] Guid? teamId,
            [FromQuery] DateTime? dueDateFrom, [FromQuery] DateTime? dueDateTo, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
            [FromQuery] string? sortBy = null, [FromQuery] string? sortDirection = null)
        {
            var res = await _mediator.Send(new SearchTasksQuery(status, assignedToUserId, teamId, dueDateFrom, dueDateTo, page, pageSize, sortBy, sortDirection));
            return Ok(res);
        }

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create(CreateTaskRequest request)
        {
            var created = await _mediator.Send(new CreateTaskCommand(request));

            // SignalR notification for assignment
            if (created.AssignedToUserId.HasValue)
            {
                await _hub.Clients.Group($"user-{created.AssignedToUserId.Value}").SendAsync("Notify", $"New task assigned: {created.Title}");
            }

            return CreatedAtAction(nameof(Search), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateTaskRequest request)
        {
            // Employees can only update their own assigned task status
            if (User.IsInRole("Employee"))
            {
                if (request.AssignedToUserId != null || request.TeamId == Guid.Empty || string.IsNullOrEmpty(request.Title))
                {
                    return Forbid();
                }
            }

            var updated = await _mediator.Send(new UpdateTaskCommand(id, request));

            // If status is Done, notify assigned user
            if (updated.AssignedToUserId.HasValue && updated.Status == TaskStatus.Done)
            {
                await _hub.Clients.Group($"user-{updated.AssignedToUserId.Value}").SendAsync("Notify", $"Task completed: {updated.Title}");
            }

            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _mediator.Send(new DeleteTaskCommand(id));
            return ok ? NoContent() : NotFound();
        }
    }
}
