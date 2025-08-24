namespace TaskTeamManagement.Application.Security.Jwt
{
    public interface IJwtTokenService
    {
        string GenerateToken(Guid userId, string email, string role);
    }
}
