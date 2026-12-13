using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    private readonly ILogger<TaskService> _logger;

    public TaskService(AppDbContext db, ILogger<TaskService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<PagedResult<TaskResponseDto>> GetAllAsync(TaskQueryParameters q, CancellationToken ct = default)
    {
        IQueryable<TaskItem> query = _db.Tasks.AsNoTracking();

        // Filters are added only if provided; EF Core turns them into a single SQL WHERE
        if (q.IsCompleted.HasValue)
            query = query.Where(t => t.IsCompleted == q.IsCompleted.Value);
        if (q.Priority.HasValue)
            query = query.Where(t => t.Priority == q.Priority.Value);
        if (q.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == q.CategoryId.Value);
        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(t => t.Title.Contains(q.Search) ||
                                     (t.Description != null && t.Description.Contains(q.Search)));

        int total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(t => t.IsCompleted)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(t => new TaskResponseDto(
                t.Id, t.Title, t.Description, t.IsCompleted, t.Priority.ToString(),
                t.DueDate, t.CreatedAt, t.UpdatedAt, t.CategoryId,
                t.Category != null ? t.Category.Name : null))
            .ToListAsync(ct);

        return new PagedResult<TaskResponseDto>(items, q.Page, q.PageSize, total);
    }

    public async Task<TaskResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var task = await _db.Tasks
            .AsNoTracking()
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        return task is null ? null : ToDto(task);
    }

    public async Task<TaskResponseDto> CreateAsync(CreateTaskDto dto, CancellationToken ct = default)
    {
        await EnsureCategoryExistsAsync(dto.CategoryId, ct);

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Created task {TaskId}", task.Id);

        await _db.Entry(task).Reference(t => t.Category).LoadAsync(ct);
        return ToDto(task);
    }

    public async Task<bool> UpdateAsync(int id, UpdateTaskDto dto, CancellationToken ct = default)
    {
        var task = await _db.Tasks.FindAsync([id], ct);
        if (task is null) return false;

        await EnsureCategoryExistsAsync(dto.CategoryId, ct);

        task.Title = dto.Title.Trim();
        task.Description = dto.Description;
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate;
        task.CategoryId = dto.CategoryId;
        task.IsCompleted = dto.IsCompleted;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> MarkCompletedAsync(int id, CancellationToken ct = default)
    {
        var task = await _db.Tasks.FindAsync([id], ct);
        if (task is null) return false;

        task.IsCompleted = true;
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var task = await _db.Tasks.FindAsync([id], ct);
        if (task is null) return false;

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Deleted task {TaskId}", id);
        return true;
    }

    private async Task EnsureCategoryExistsAsync(int? categoryId, CancellationToken ct)
    {
        if (categoryId is null) return;
        bool exists = await _db.Categories.AnyAsync(c => c.Id == categoryId, ct);
        if (!exists)
            throw new KeyNotFoundException($"Category {categoryId} does not exist.");
    }

    private static TaskResponseDto ToDto(TaskItem t) => new(
        t.Id, t.Title, t.Description, t.IsCompleted, t.Priority.ToString(),
        t.DueDate, t.CreatedAt, t.UpdatedAt, t.CategoryId, t.Category?.Name);
}
