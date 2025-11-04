using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Data;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Repositories;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Project?> GetByIdWithTasksAsync(Guid id)
    {
        return await _dbSet
            .Include(p => p.Tasks)
            .Include(p => p.Manager)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}

