using System.ComponentModel.DataAnnotations;
using TaskManagerApi.Models;

namespace TaskManagerApi.DTOs;

// What the client SENDS to create a task
public class CreateTaskDto
{
    [Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [EnumDataType(typeof(Priority))]
    public Priority Priority { get; set; } = Priority.Medium;

    public DateTime? DueDate { get; set; }

    public int? CategoryId { get; set; }
}

// What the client SENDS to update a task (full update, PUT)
public class UpdateTaskDto : CreateTaskDto
{
    public bool IsCompleted { get; set; }
}

// What the API RETURNS
public record TaskResponseDto(
    int Id,
    string Title,
    string? Description,
    bool IsCompleted,
    string Priority,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int? CategoryId,
    string? CategoryName);

// Query-string filters for GET /api/tasks
public class TaskQueryParameters
{
    public bool? IsCompleted { get; set; }
    public Priority? Priority { get; set; }
    public int? CategoryId { get; set; }
    public string? Search { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class CreateCategoryDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}

public record CategoryResponseDto(int Id, string Name, int TaskCount);
