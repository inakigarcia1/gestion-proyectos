using AutoMapper;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class ResourceService : IResourceService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ResourceService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ResourceDto>> GetAllResourcesAsync()
    {
        var resources = await _unitOfWork.Resources.GetAllAsync();
        return _mapper.Map<IEnumerable<ResourceDto>>(resources);
    }

    public async Task<ResourceDto> CreateResourceAsync(CreateResourceDto dto)
    {
        var resource = _mapper.Map<Domain.Entities.Resource>(dto);
        await _unitOfWork.Resources.AddAsync(resource);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<ResourceDto>(resource);
    }

    public async Task<ResourceDto> UpdateResourceAsync(Guid id, ResourceDto dto)
    {
        var resource = await _unitOfWork.Resources.GetByIdAsync(id);
        if (resource == null)
            throw new InvalidOperationException("Recurso no encontrado.");

        resource.Name = dto.Name;
        resource.Type = Enum.Parse<Domain.Entities.ResourceType>(dto.Type, true);
        resource.HourlyRate = dto.HourlyRate;
        resource.AssignedHours = dto.AssignedHours;
        resource.AvailableHours = dto.AvailableHours;
        resource.TotalHours = dto.TotalHours;

        // Validar que assigned_hours + available_hours <= total_hours
        if (resource.AssignedHours + resource.AvailableHours > resource.TotalHours)
            throw new InvalidOperationException("La suma de horas asignadas y disponibles no puede superar las horas totales.");

        await _unitOfWork.Resources.UpdateAsync(resource);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<ResourceDto>(resource);
    }

    public async Task DeleteResourceAsync(Guid id)
    {
        var resource = await _unitOfWork.Resources.GetByIdAsync(id);
        if (resource == null)
            throw new InvalidOperationException("Recurso no encontrado.");

        await _unitOfWork.Resources.DeleteAsync(resource);
        await _unitOfWork.SaveChangesAsync();
    }
}

