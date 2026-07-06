using TaskManagementAPI.DTOs.Tasks;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;

namespace TaskManagementAPI.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repo;

    public TaskService(ITaskRepository repo)
    {
        _repo = repo;
    }

    public async Task<PagedResponse<TaskResponse>> GetAllAsync(
        int userId, int page, int pageSize,
        Models.TaskStatus? status, TaskPriority? priority)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var (items, totalCount) = await _repo.GetAllAsync(userId, page, pageSize, status, priority);

        return new PagedResponse<TaskResponse>(
            Items: items.Select(MapToResponse),
            TotalCount: totalCount,
            Page: page,
            PageSize: pageSize,
            TotalPages: (int)Math.Ceiling(totalCount / (double)pageSize));
    }

    public async Task<TaskResponse?> GetByIdAsync(int id, int userId)
    {
        var task = await _repo.GetByIdAsync(id, userId);
        return task is null ? null : MapToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            UserId = userId
        };

        var created = await _repo.CreateAsync(task);
        return MapToResponse(created);
    }

    public async Task<TaskResponse?> UpdateAsync(int id, int userId, UpdateTaskRequest request)
    {
        var existing = await _repo.GetByIdAsync(id, userId);
        if (existing is null) return null;

        existing.Title = request.Title;
        existing.Description = request.Description;
        existing.Priority = request.Priority;
        existing.DueDate = request.DueDate;

        var updated = await _repo.UpdateAsync(existing);
        return updated is null ? null : MapToResponse(updated);
    }

    public async Task<TaskResponse?> UpdateStatusAsync(int id, int userId, UpdateTaskStatusRequest request)
    {
        var existing = await _repo.GetByIdAsync(id, userId);
        if (existing is null) return null;

        existing.Status = request.Status;

        var updated = await _repo.UpdateAsync(existing);
        return updated is null ? null : MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        return await _repo.DeleteAsync(id, userId);
    }

    private static TaskResponse MapToResponse(TaskItem t) =>
        new(t.Id, t.Title, t.Description,
            t.Status.ToString(), t.Priority.ToString(),
            t.DueDate, t.CreatedAt, t.UpdatedAt);
}
