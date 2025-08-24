using TaskTeamManagement.Domain.Enums;
using TaskStatus = TaskTeamManagement.Domain.Enums.TaskStatus;

namespace TaskTeamManagement.Application.DTOs
{
    public record TaskDto(
        Guid Id,
        string Title,
        string? Description,
        TaskStatus Status,
        Guid? AssignedToUserId,
        Guid CreatedByUserId,
        Guid TeamId,
        DateTime? DueDate
    );

    public record CreateTaskRequest(
        string Title,
        string? Description,
        Guid? AssignedToUserId,
        Guid TeamId,
        DateTime? DueDate
    );

    public record UpdateTaskRequest(
        string Title,
        string? Description,
        TaskStatus Status,
        Guid? AssignedToUserId,
        Guid TeamId,
        DateTime? DueDate
    );
}
