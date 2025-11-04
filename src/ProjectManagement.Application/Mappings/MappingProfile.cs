using AutoMapper;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Project mappings
        CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("yyyy-MM-dd")))
            .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("yyyy-MM-dd")))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString().ToLower()));
        
        CreateMap<CreateProjectDto, Project>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => DateTime.Parse(src.StartDate)))
            .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => DateTime.Parse(src.EndDate)))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => ProjectStatus.Active));

        // ProjectTask mappings
        CreateMap<ProjectTask, TaskDto>()
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("yyyy-MM-dd")))
            .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("yyyy-MM-dd")))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString().ToLower()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => FormatTaskStatus(src.Status)));
        
        CreateMap<CreateTaskDto, ProjectTask>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => DateTime.Parse(src.StartDate)))
            .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => DateTime.Parse(src.EndDate)))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => Enum.Parse<Priority>(src.Priority, true)))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => ParseTaskStatus(src.Status)));

        // Resource mappings
        CreateMap<Resource, ResourceDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString().ToLower()));
        
        CreateMap<CreateResourceDto, Resource>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => Enum.Parse<ResourceType>(src.Type, true)));

        // TeamMember mappings
        CreateMap<TeamMember, TeamMemberDto>();
        CreateMap<TeamMember, UpdateTeamMemberDto>();
        CreateMap<CreateTeamMemberDto, TeamMember>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));

        // ResourceAssignment mappings
        CreateMap<ResourceAssignment, ResourceAssignmentDto>()
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("yyyy-MM-dd")))
            .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("yyyy-MM-dd")));
        
        CreateMap<CreateResourceAssignmentDto, ResourceAssignment>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => DateTime.Parse(src.StartDate)))
            .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => DateTime.Parse(src.EndDate)));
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

    private static string FormatTaskStatus(ProjectTaskStatus status)
    {
        return status switch
        {
            ProjectTaskStatus.NotStarted => "not_started",
            ProjectTaskStatus.InProgress => "in_progress",
            ProjectTaskStatus.Completed => "completed",
            ProjectTaskStatus.Blocked => "blocked",
            _ => "not_started"
        };
    }
}

