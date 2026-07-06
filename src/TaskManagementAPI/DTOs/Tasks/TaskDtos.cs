using System.ComponentModel.DataAnnotations;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.DTOs.Tasks;

public record CreateTaskRequest(
    [Required][MaxLength(200)] string Title,
    [MaxLength(1000)] string? Description,
    TaskPriority Priority,
    DateTime? DueDate
);

public record UpdateTaskRequest(
    [Required][MaxLength(200)] string Title,
    [MaxLength(1000)] string? Description,
    TaskPriority Priority,
    DateTime? DueDate
);

public record UpdateTaskStatusRequest(
    [Required] Models.TaskStatus Status
);

public record TaskResponse(
    int Id,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record PagedResponse<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
