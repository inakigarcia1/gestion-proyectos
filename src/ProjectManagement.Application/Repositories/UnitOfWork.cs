using ProjectManagement.Domain.Data;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IProjectRepository? _projects;
    private ITaskRepository? _tasks;
    private IResourceRepository? _resources;
    private ITeamMemberRepository? _teamMembers;
    private IResourceAssignmentRepository? _resourceAssignments;
    private IClientRepository? _clients;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IProjectRepository Projects => _projects ??= new ProjectRepository(_context);
    public ITaskRepository Tasks => _tasks ??= new TaskRepository(_context);
    public IResourceRepository Resources => _resources ??= new ResourceRepository(_context);
    public ITeamMemberRepository TeamMembers => _teamMembers ??= new TeamMemberRepository(_context);
    public IResourceAssignmentRepository ResourceAssignments => _resourceAssignments ??= new ResourceAssignmentRepository(_context);
    public IClientRepository Clients => _clients ??= new ClientRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

