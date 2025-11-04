using ProjectManagement.Application.DTOs;

namespace ProjectManagement.Application.Services;

public interface IAssignmentService
{
    Task<IEnumerable<ResourceAssignmentDto>> GetAllAssignmentsAsync();
}

