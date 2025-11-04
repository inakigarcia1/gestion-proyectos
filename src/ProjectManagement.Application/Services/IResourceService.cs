using ProjectManagement.Application.DTOs;

namespace ProjectManagement.Application.Services;

public interface IResourceService
{
    Task<IEnumerable<ResourceDto>> GetAllResourcesAsync();
    Task<ResourceDto> CreateResourceAsync(CreateResourceDto dto);
    Task<ResourceDto> UpdateResourceAsync(Guid id, ResourceDto dto);
    Task DeleteResourceAsync(Guid id);
}

