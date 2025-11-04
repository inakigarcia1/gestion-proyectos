using AutoMapper;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TaskService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
    {
        var tasks = await _unitOfWork.Tasks.GetAllAsync();
        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }

    public async Task<CreateTaskResponseDto> CreateTaskAsync(CreateTaskDto dto)
    {
        // Validar que el proyecto existe y está activo
        var project = await _unitOfWork.Projects.GetByIdAsync(dto.ProjectId);
        if (project == null)
            throw new InvalidOperationException("Proyecto no encontrado.");
        
        if (project.Status == ProjectStatus.Closed)
            throw new InvalidOperationException("No se pueden crear tareas en proyectos cerrados.");

        // Validar fechas dentro del rango del proyecto
        var taskStartDate = DateTime.Parse(dto.StartDate);
        var taskEndDate = DateTime.Parse(dto.EndDate);
        if (taskStartDate < project.StartDate || taskEndDate > project.EndDate)
            throw new InvalidOperationException("Las fechas de la tarea deben estar dentro del rango del proyecto.");

        // Validar progreso
        if (dto.Progress < 0 || dto.Progress > 100)
            throw new InvalidOperationException("El porcentaje de avance debe estar entre 0 y 100.");

        // Crear la tarea
        var task = _mapper.Map<ProjectTask>(dto);
        if (dto.Progress == 100)
        {
            task.Status = ProjectTaskStatus.Completed;
            task.Completed = true;
        }

        await _unitOfWork.Tasks.AddAsync(task);

        // Crear asignaciones y actualizar recursos
        var newAssignments = new List<ResourceAssignment>();
        var updatedResources = new List<Resource>();

        foreach (var assignmentDto in dto.Assignments)
        {
            var resource = await _unitOfWork.Resources.GetByIdAsync(assignmentDto.ResourceId);
            if (resource == null)
                throw new InvalidOperationException($"Recurso con ID {assignmentDto.ResourceId} no encontrado.");

            // Validar disponibilidad
            if (resource.AvailableHours < assignmentDto.HoursAssigned)
                throw new InvalidOperationException($"El recurso {resource.Name} no tiene suficientes horas disponibles. Disponibles: {resource.AvailableHours}, Requeridas: {assignmentDto.HoursAssigned}");

            // Validar que no se supere total_hours
            var newAssignedHours = resource.AssignedHours + assignmentDto.HoursAssigned;
            if (newAssignedHours > resource.TotalHours)
                throw new InvalidOperationException($"Se está sobreasignando el recurso {resource.Name}. Total horas: {resource.TotalHours}, Asignadas: {resource.AssignedHours}, Nuevas: {assignmentDto.HoursAssigned}");

            var assignment = _mapper.Map<ResourceAssignment>(assignmentDto);
            assignment.TaskId = task.Id;
            await _unitOfWork.ResourceAssignments.AddAsync(assignment);
            newAssignments.Add(assignment);

            // Actualizar recursos
            resource.AvailableHours -= assignmentDto.HoursAssigned;
            resource.AssignedHours += assignmentDto.HoursAssigned;
            await _unitOfWork.Resources.UpdateAsync(resource);
            updatedResources.Add(resource);
        }

        await _unitOfWork.SaveChangesAsync();

        return new CreateTaskResponseDto
        {
            Task = _mapper.Map<TaskDto>(task),
            NewAssignments = _mapper.Map<List<ResourceAssignmentDto>>(newAssignments),
            UpdatedResources = _mapper.Map<List<ResourceDto>>(updatedResources)
        };
    }

    public async Task<UpdateTaskResponseDto> UpdateTaskAsync(Guid id, UpdateTaskDto dto)
    {
        var task = await _unitOfWork.Tasks.GetByIdWithAssignmentsAsync(id);
        if (task == null)
            throw new InvalidOperationException("Tarea no encontrada.");

        // Validar que el proyecto no esté cerrado
        var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId);
        if (project?.Status == ProjectStatus.Closed)
            throw new InvalidOperationException("No se pueden modificar tareas de proyectos cerrados.");

        // Validar fechas
        var taskStartDate = DateTime.Parse(dto.StartDate);
        var taskEndDate = DateTime.Parse(dto.EndDate);
        if (project != null && (taskStartDate < project.StartDate || taskEndDate > project.EndDate))
            throw new InvalidOperationException("Las fechas de la tarea deben estar dentro del rango del proyecto.");

        // Validar progreso
        if (dto.Progress < 0 || dto.Progress > 100)
            throw new InvalidOperationException("El porcentaje de avance debe estar entre 0 y 100.");

        // Actualizar tarea
        task.Name = dto.Name;
        task.Description = dto.Description;
        task.StartDate = DateTime.Parse(dto.StartDate);
        task.EndDate = DateTime.Parse(dto.EndDate);
        task.AssigneeId = dto.AssigneeId;
        task.Priority = Enum.Parse<Priority>(dto.Priority, true);
        task.Status = ParseTaskStatus(dto.Status);
        task.Progress = dto.Progress;
        task.BudgetAllocated = dto.BudgetAllocated;
        task.EstimatedHours = dto.EstimatedHours;

        if (dto.Progress == 100)
        {
            task.Status = ProjectTaskStatus.Completed;
            task.Completed = true;
        }

        // Devolver horas de asignaciones antiguas
        var oldAssignments = task.ResourceAssignments.ToList();
        var resources = await _unitOfWork.Resources.GetAllAsync();
        var resourcesDict = resources.ToDictionary(r => r.Id);

        foreach (var oldAssignment in oldAssignments)
        {
            if (resourcesDict.TryGetValue(oldAssignment.ResourceId, out var resource))
            {
                resource.AvailableHours += oldAssignment.HoursAssigned;
                resource.AssignedHours = Math.Max(0, resource.AssignedHours - oldAssignment.HoursAssigned);
                await _unitOfWork.Resources.UpdateAsync(resource);
            }
            await _unitOfWork.ResourceAssignments.DeleteAsync(oldAssignment);
        }

        // Crear nuevas asignaciones
        var updatedAssignments = new List<ResourceAssignment>();
        foreach (var assignmentDto in dto.Assignments)
        {
            var resource = await _unitOfWork.Resources.GetByIdAsync(assignmentDto.ResourceId);
            if (resource == null)
                throw new InvalidOperationException($"Recurso con ID {assignmentDto.ResourceId} no encontrado.");

            if (resource.AvailableHours < assignmentDto.HoursAssigned)
                throw new InvalidOperationException($"El recurso {resource.Name} no tiene suficientes horas disponibles.");

            var newAssignedHours = resource.AssignedHours + assignmentDto.HoursAssigned;
            if (newAssignedHours > resource.TotalHours)
                throw new InvalidOperationException($"Se está sobreasignando el recurso {resource.Name}.");

            var assignment = _mapper.Map<ResourceAssignment>(assignmentDto);
            assignment.TaskId = id;
            await _unitOfWork.ResourceAssignments.AddAsync(assignment);
            updatedAssignments.Add(assignment);

            resource.AvailableHours -= assignmentDto.HoursAssigned;
            resource.AssignedHours += assignmentDto.HoursAssigned;
            await _unitOfWork.Resources.UpdateAsync(resource);
        }

        await _unitOfWork.Tasks.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return new UpdateTaskResponseDto
        {
            Task = _mapper.Map<TaskDto>(task),
            UpdatedAssignments = _mapper.Map<List<ResourceAssignmentDto>>(updatedAssignments)
        };
    }

    public async Task DeleteTaskAsync(Guid id)
    {
        var task = await _unitOfWork.Tasks.GetByIdWithAssignmentsAsync(id);
        if (task == null)
            throw new InvalidOperationException("Tarea no encontrada.");

        // Devolver horas a los recursos
        var resources = await _unitOfWork.Resources.GetAllAsync();
        var resourcesDict = resources.ToDictionary(r => r.Id);

        foreach (var assignment in task.ResourceAssignments)
        {
            if (resourcesDict.TryGetValue(assignment.ResourceId, out var resource))
            {
                resource.AvailableHours += assignment.HoursAssigned;
                resource.AssignedHours = Math.Max(0, resource.AssignedHours - assignment.HoursAssigned);
                await _unitOfWork.Resources.UpdateAsync(resource);
            }
        }

        await _unitOfWork.Tasks.DeleteAsync(task);
        await _unitOfWork.SaveChangesAsync();
    }

    private static ProjectTaskStatus ParseTaskStatus(string status)
    {
        return status.ToLower() switch
        {
            "not_started" => ProjectTaskStatus.NotStarted,
            "in_progress" => ProjectTaskStatus.InProgress,
            "completed" => ProjectTaskStatus.Completed,
            "blocked" => ProjectTaskStatus.Blocked,
            _ => ProjectTaskStatus.NotStarted
        };
    }
}

