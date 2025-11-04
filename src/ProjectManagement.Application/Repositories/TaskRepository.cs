using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Data;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Repositories;

public class TaskRepository : Repository<ProjectTask>, ITaskRepository
{
    public TaskRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async System.Threading.Tasks.Task<ProjectTask?> GetByIdWithAssignmentsAsync(Guid id)
    {
        return await _dbSet
            .Include(t => t.ResourceAssignments)
            .ThenInclude(ra => ra.Resource)
            .Include(t => t.Project)
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async System.Threading.Tasks.Task<IEnumerable<ProjectTask>> GetByProjectIdAsync(Guid projectId)
    {
        return await _dbSet
            .Include(t => t.ResourceAssignments)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();
    }
}

