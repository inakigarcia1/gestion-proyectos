using AutoMapper;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Application.Helpers;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class TeamMemberService : ITeamMemberService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TeamMemberService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TeamMemberDto>> GetAllTeamMembersAsync()
    {
        var members = await _unitOfWork.TeamMembers.GetAllAsync();
        return _mapper.Map<IEnumerable<TeamMemberDto>>(members);
    }

    public async Task<TeamMemberDto> CreateTeamMemberAsync(CreateTeamMemberDto dto)
    {
        // Validar que el email no exista
        var existing = await _unitOfWork.TeamMembers.GetByEmailAsync(dto.Email);
        if (existing != null)
            throw new InvalidOperationException("Ya existe un miembro del equipo con ese email.");

        var member = _mapper.Map<Domain.Entities.TeamMember>(dto);
        member.Password = PasswordHasher.Hash(dto.Password);
        await _unitOfWork.TeamMembers.AddAsync(member);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<TeamMemberDto>(member);
    }

    public async Task<UpdateTeamMemberDto> UpdateTeamMemberAsync(Guid id, UpdateTeamMemberDto dto)
    {
        var member = await _unitOfWork.TeamMembers.GetByIdAsync(id);
        if (member == null)
            throw new InvalidOperationException("Miembro del equipo no encontrado.");

        // Validar email único si cambió
        if (member.Email != dto.Email)
        {
            var existing = await _unitOfWork.TeamMembers.GetByEmailAsync(dto.Email);
            if (existing != null && existing.Id != id)
                throw new InvalidOperationException("Ya existe otro miembro del equipo con ese email.");
        }

        member.Name = dto.Name;
        member.Dni = dto.Dni;
        member.Phone = dto.Phone;
        member.Email = dto.Email;
        member.Domicilio = dto.Domicilio;
        member.Password = PasswordHasher.Hash(dto.Password);

        await _unitOfWork.TeamMembers.UpdateAsync(member);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<UpdateTeamMemberDto>(member);
    }

    public async Task DeleteTeamMemberAsync(Guid id)
    {
        var member = await _unitOfWork.TeamMembers.GetByIdAsync(id);
        if (member == null)
            throw new InvalidOperationException("Miembro del equipo no encontrado.");

        await _unitOfWork.TeamMembers.DeleteAsync(member);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<TeamMemberDto> LoginAsync(LoginDto dto)
    {
        var member = await _unitOfWork.TeamMembers.GetByEmailAsync(dto.Email);
        if (member == null || !PasswordHasher.Verify(dto.Password, member.Password))
            throw new InvalidOperationException("Credenciales Invalidas");

        return _mapper.Map<TeamMemberDto>(member);
    }
}

