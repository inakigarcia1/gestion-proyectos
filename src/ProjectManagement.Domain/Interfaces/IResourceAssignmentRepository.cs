using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Domain.Interfaces;

public interface IResourceAssignmentRepository : IRepository<ResourceAssignment>
{
    Task<IEnumerable<ResourceAssignment>> GetByTaskIdAsync(Guid taskId);
    Task<IEnumerable<ResourceAssignment>> GetByResourceIdAsync(Guid resourceId);
}

