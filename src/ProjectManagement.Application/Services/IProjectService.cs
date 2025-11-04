using ProjectManagement.Application.DTOs;

namespace ProjectManagement.Application.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();
    Task<ProjectDto?> GetProjectByIdAsync(Guid id);
    Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto);
    Task<ProjectDto> UpdateProjectAsync(Guid id, ProjectDto dto);
    Task DeleteProjectAsync(Guid id);
}

