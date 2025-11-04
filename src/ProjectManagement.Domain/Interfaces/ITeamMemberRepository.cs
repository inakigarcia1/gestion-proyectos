using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Domain.Interfaces;

public interface ITeamMemberRepository : IRepository<TeamMember>
{
    Task<TeamMember?> GetByEmailAsync(string email);
}

