using AutoMapper;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class AssignmentService : IAssignmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AssignmentService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ResourceAssignmentDto>> GetAllAssignmentsAsync()
    {
        var assignments = await _unitOfWork.ResourceAssignments.GetAllAsync();
        return _mapper.Map<IEnumerable<ResourceAssignmentDto>>(assignments);
    }
}

