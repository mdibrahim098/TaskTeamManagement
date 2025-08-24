namespace TaskTeamManagement.Infrastructure.Security.Jwt
{
    public class JwtSettings
    {
        public string Issuer { get; set; } = "TaskTeamManagement";
        public string Audience { get; set; } = "TaskTeamManagement";
        public string SecretKey { get; set; } = "PLEASE_CHANGE_ME_SUPER_SECRET_KEY_1234567890";
        public int ExpiryMinutes { get; set; } = 120;
    }
}
