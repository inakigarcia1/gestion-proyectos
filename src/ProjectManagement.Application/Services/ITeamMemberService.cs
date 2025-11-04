using ProjectManagement.Application.DTOs;

namespace ProjectManagement.Application.Services;

public interface ITeamMemberService
{
    Task<IEnumerable<TeamMemberDto>> GetAllTeamMembersAsync();
    Task<TeamMemberDto> CreateTeamMemberAsync(CreateTeamMemberDto dto);
    Task<UpdateTeamMemberDto> UpdateTeamMemberAsync(Guid id, UpdateTeamMemberDto dto);
    Task DeleteTeamMemberAsync(Guid id);
    Task<TeamMemberDto> LoginAsync(LoginDto dto);
}

