using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TaskTeamManagement.Application.Abstractions;

namespace TaskTeamManagement.Api.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _http;

        public CurrentUserService(IHttpContextAccessor http)
        {
            _http = http;
        }

        public Guid UserId
        {
            get
            {
                var sub = _http.HttpContext?.User?.Claims?.FirstOrDefault(c => c.Type == "uid")?.Value;
                return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
            }
        }

        public string? Role => _http.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value;
    }
}
