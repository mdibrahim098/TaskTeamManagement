using System;

namespace TaskTeamManagement.Application.Abstractions
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }
        string? Role { get; }
    }
}
