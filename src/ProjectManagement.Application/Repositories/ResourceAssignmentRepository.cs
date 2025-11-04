using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Data;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Repositories;

public class ResourceAssignmentRepository : Repository<ResourceAssignment>, IResourceAssignmentRepository
{
    public ResourceAssignmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ResourceAssignment>> GetByTaskIdAsync(Guid taskId)
    {
        return await _dbSet
            .Include(ra => ra.Resource)
            .Where(ra => ra.TaskId == taskId)
            .ToListAsync();
    }

    public async Task<IEnumerable<ResourceAssignment>> GetByResourceIdAsync(Guid resourceId)
    {
        return await _dbSet
            .Include(ra => ra.Task)
            .Where(ra => ra.ResourceId == resourceId)
            .ToListAsync();
    }
}

