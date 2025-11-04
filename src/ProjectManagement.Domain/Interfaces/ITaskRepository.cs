using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Domain.Interfaces;

public interface ITaskRepository : IRepository<ProjectTask>
{
    System.Threading.Tasks.Task<ProjectTask?> GetByIdWithAssignmentsAsync(Guid id);
    System.Threading.Tasks.Task<IEnumerable<ProjectTask>> GetByProjectIdAsync(Guid projectId);
}

