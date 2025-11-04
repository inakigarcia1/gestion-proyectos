using ProjectManagement.Application.DTOs;

namespace ProjectManagement.Application.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetAllTasksAsync();
    Task<CreateTaskResponseDto> CreateTaskAsync(CreateTaskDto dto);
    Task<UpdateTaskResponseDto> UpdateTaskAsync(Guid id, UpdateTaskDto dto);
    Task DeleteTaskAsync(Guid id);
}

