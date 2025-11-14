namespace ProjectManagement.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProjectRepository Projects { get; }
    ITaskRepository Tasks { get; }
    IResourceRepository Resources { get; }
    ITeamMemberRepository TeamMembers { get; }
    IResourceAssignmentRepository ResourceAssignments { get; }
    IClientRepository Clients { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}