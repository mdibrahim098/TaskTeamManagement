using System;

namespace TaskTeamManagement.Application.DTOs
{
    public record TeamDto(Guid Id, string Name, string? Description);
    public record CreateTeamRequest(string Name, string? Description);
    public record UpdateTeamRequest(string Name, string? Description);
}
