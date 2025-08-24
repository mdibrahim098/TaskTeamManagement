
using TaskTeamManagement.Domain.Enums;

namespace TaskTeamManagement.Application.DTOs
{
    public record UserDto(Guid Id, string FullName, string Email, Role Role);
    public record CreateUserRequest(string FullName, string Email, string Password, Role Role);
    public record UpdateUserRequest(string FullName, string Email, Role Role);
}
