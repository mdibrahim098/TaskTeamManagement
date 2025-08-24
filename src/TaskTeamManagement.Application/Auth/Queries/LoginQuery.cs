using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;
using TaskTeamManagement.Application.Security.Jwt;

namespace TaskTeamManagement.Application.Auth.Queries
{
    public record LoginQuery(LoginRequest Request) : IRequest<LoginResponse>;

    public class LoginQueryHandler : IRequestHandler<LoginQuery, LoginResponse>
    {
        private readonly IAppDbContext _db;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtTokenService _jwt;

        public LoginQueryHandler(IAppDbContext db, IPasswordHasher hasher, IJwtTokenService jwt)
        {
            _db = db;
            _hasher = hasher;
            _jwt = jwt;
        }

        public async Task<LoginResponse> Handle(LoginQuery q, CancellationToken ct)
        {
            var user = await _db.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == q.Request.Email, ct);

            if (user == null || !_hasher.Verify(q.Request.Password, user.PasswordHash))
            {
                throw new System.Exception("Invalid credentials");
            }

            var token = _jwt.GenerateToken(user.Id, user.Email, user.Role.ToString());

            return new LoginResponse(token, user.FullName, user.Email, user.Role.ToString());
        }
    }
}
