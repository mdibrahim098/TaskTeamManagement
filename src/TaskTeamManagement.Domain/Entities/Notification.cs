using TaskTeamManagement.Domain.Common;
using System;

namespace TaskTeamManagement.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public Guid UserId { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public string? Type { get; set; }
    }
}
