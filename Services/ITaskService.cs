using TaskManagerApi.DTOs;

namespace TaskManagerApi.Services;

public interface ITaskService
{
    Task<PagedResult<TaskResponseDto>> GetAllAsync(TaskQueryParameters query, CancellationToken ct = default);
    Task<TaskResponseDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TaskResponseDto> CreateAsync(CreateTaskDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateTaskDto dto, CancellationToken ct = default);
    Task<bool> MarkCompletedAsync(int id, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
