using AutoMapper;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProjectService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
    {
        var projects = await _unitOfWork.Projects.GetAllAsync();
        return _mapper.Map<IEnumerable<ProjectDto>>(projects);
    }

    public async Task<ProjectDto?> GetProjectByIdAsync(Guid id)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id);
        return project == null ? null : _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
    {
        // Validar que el manager existe
        var manager = await _unitOfWork.TeamMembers.GetByIdAsync(dto.ManagerId);
        if (manager == null)
            throw new InvalidOperationException("El PM asignado no existe.");

        var project = _mapper.Map<Domain.Entities.Project>(dto);
        await _unitOfWork.Projects.AddAsync(project);
        await _unitOfWork.SaveChangesAsync();
        
        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto> UpdateProjectAsync(Guid id, ProjectDto dto)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id);
        if (project == null)
            throw new InvalidOperationException("Proyecto no encontrado.");

        // Validar que el proyecto no esté cerrado
        if (project.Status == Domain.Entities.ProjectStatus.Closed)
            throw new InvalidOperationException("No se pueden modificar proyectos cerrados.");

        project.Name = dto.Name;
        project.Description = dto.Description;
        project.StartDate = DateTime.Parse(dto.StartDate);
        project.EndDate = DateTime.Parse(dto.EndDate);
        project.TotalBudget = dto.TotalBudget;
        project.ManagerId = dto.ManagerId;
        project.ClientId = dto.ClientId;
        project.Status = Enum.Parse<Domain.Entities.ProjectStatus>(dto.Status, true);

        // Validar presupuesto
        var projectTasks = await _unitOfWork.Tasks.GetByProjectIdAsync(id);
        var totalBudgetAllocated = projectTasks.Sum(t => t.BudgetAllocated);
        if (project.TotalBudget < totalBudgetAllocated)
            throw new InvalidOperationException("El presupuesto total no puede ser menor a la suma de presupuestos asignados a las tareas.");

        await _unitOfWork.Projects.UpdateAsync(project);
        await _unitOfWork.SaveChangesAsync();
        
        return _mapper.Map<ProjectDto>(project);
    }

    public async Task DeleteProjectAsync(Guid id)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id);
        if (project == null)
            throw new InvalidOperationException("Proyecto no encontrado.");

        await _unitOfWork.Projects.DeleteAsync(project);
        await _unitOfWork.SaveChangesAsync();
    }
}

