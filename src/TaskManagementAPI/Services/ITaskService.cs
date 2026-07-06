using TaskManagementAPI.DTOs.Tasks;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Services;

public interface ITaskService
{
    Task<PagedResponse<TaskResponse>> GetAllAsync(
        int userId, int page, int pageSize,
        Models.TaskStatus? status, TaskPriority? priority);

    Task<TaskResponse?> GetByIdAsync(int id, int userId);
    Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request);
    Task<TaskResponse?> UpdateAsync(int id, int userId, UpdateTaskRequest request);
    Task<TaskResponse?> UpdateStatusAsync(int id, int userId, UpdateTaskStatusRequest request);
    Task<bool> DeleteAsync(int id, int userId);
}
