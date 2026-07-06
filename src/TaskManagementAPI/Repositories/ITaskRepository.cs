using TaskManagementAPI.DTOs.Tasks;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories;

public interface ITaskRepository
{
    Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetAllAsync(
        int userId, int page, int pageSize, Models.TaskStatus? status, TaskPriority? priority);

    Task<TaskItem?> GetByIdAsync(int id, int userId);
    Task<TaskItem> CreateAsync(TaskItem task);
    Task<TaskItem?> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(int id, int userId);
}
