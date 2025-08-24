using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Infrastructure.Persistence;

namespace TaskTeamManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public NotificationsController(AppDbContext db) { _db = db; }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyNotifications()
        {
            var uidStr = User.FindFirst("uid")?.Value;
            if (uidStr == null) return Unauthorized();
            var uid = Guid.Parse(uidStr);

            var items = await _db.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == uid)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return Ok(items);
        }
    }
}
