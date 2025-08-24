using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Application.DTOs;
using TaskTeamManagement.Domain.Enums;
using TaskStatus = TaskTeamManagement.Domain.Enums.TaskStatus;

namespace TaskTeamManagement.Application.Tasks.Queries
{
    public record SearchTasksQuery(TaskStatus? Status, Guid? AssignedToUserId, Guid? TeamId, DateTime? DueDateFrom, DateTime? DueDateTo,
        int Page = 1, int PageSize = 20, string? SortBy = null, string? SortDirection = null) : IRequest<PaginatedResult<TaskDto>>;

    public class SearchTasksQueryHandler : IRequestHandler<SearchTasksQuery, PaginatedResult<TaskDto>>
    {
        private readonly IAppDbContext _db;

        public SearchTasksQueryHandler(IAppDbContext db)
        {
            _db = db;
        }

        public async Task<PaginatedResult<TaskDto>> Handle(SearchTasksQuery request, CancellationToken cancellationToken)
        {
            var query = _db.Tasks.AsNoTracking().AsQueryable();

            if (request.Status.HasValue) query = query.Where(t => t.Status == request.Status.Value);
            if (request.AssignedToUserId.HasValue) query = query.Where(t => t.AssignedToUserId == request.AssignedToUserId);
            if (request.TeamId.HasValue) query = query.Where(t => t.TeamId == request.TeamId);
            if (request.DueDateFrom.HasValue) query = query.Where(t => t.DueDate >= request.DueDateFrom);
            if (request.DueDateTo.HasValue) query = query.Where(t => t.DueDate <= request.DueDateTo);

            // Sorting
            var sortBy = (request.SortBy ?? "CreatedAt").ToLowerInvariant();
            var sortDir = (request.SortDirection ?? "desc").ToLowerInvariant();

            query = (sortBy, sortDir) switch
            {
                ("title", "asc") => query.OrderBy(t => t.Title),
                ("title", "desc") => query.OrderByDescending(t => t.Title),
                ("duedate", "asc") => query.OrderBy(t => t.DueDate),
                ("duedate", "desc") => query.OrderByDescending(t => t.DueDate),
                ("status", "asc") => query.OrderBy(t => t.Status),
                ("status", "desc") => query.OrderByDescending(t => t.Status),
                _ when sortDir == "asc" => query.OrderBy(t => t.CreatedAt),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.AssignedToUserId, t.CreatedByUserId, t.TeamId, t.DueDate))
                .ToListAsync(cancellationToken);

            return new PaginatedResult<TaskDto>(items, request.Page, request.PageSize, total);
        }
    }
}
