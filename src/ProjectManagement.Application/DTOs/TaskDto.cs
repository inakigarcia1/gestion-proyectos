using System.Text.Json.Serialization;

namespace ProjectManagement.Application.DTOs;

public class TaskDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("project_id")]
    public Guid ProjectId { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("start_date")]
    public string StartDate { get; set; } = string.Empty;
    
    [JsonPropertyName("end_date")]
    public string EndDate { get; set; } = string.Empty;
    
    [JsonPropertyName("assignee_id")]
    public Guid AssigneeId { get; set; }
    
    [JsonPropertyName("priority")]
    public string Priority { get; set; } = string.Empty;
    
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
    
    [JsonPropertyName("completed")]
    public bool Completed { get; set; }
    
    [JsonPropertyName("progress")]
    public int Progress { get; set; }
    
    [JsonPropertyName("budget_allocated")]
    public decimal BudgetAllocated { get; set; }
    
    [JsonPropertyName("estimated_hours")]
    public int EstimatedHours { get; set; }
}

public class CreateTaskDto
{
    [JsonPropertyName("project_id")]
    public Guid ProjectId { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("start_date")]
    public string StartDate { get; set; } = string.Empty;
    
    [JsonPropertyName("end_date")]
    public string EndDate { get; set; } = string.Empty;
    
    [JsonPropertyName("assignee_id")]
    public Guid AssigneeId { get; set; }
    
    [JsonPropertyName("priority")]
    public string Priority { get; set; } = string.Empty;
    
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
    
    [JsonPropertyName("completed")]
    public bool Completed { get; set; }
    
    [JsonPropertyName("progress")]
    public int Progress { get; set; }
    
    [JsonPropertyName("budget_allocated")]
    public decimal BudgetAllocated { get; set; }
    
    [JsonPropertyName("estimated_hours")]
    public int EstimatedHours { get; set; }
    
    [JsonPropertyName("assignments")]
    public List<CreateResourceAssignmentDto> Assignments { get; set; } = new();
}

public class CreateResourceAssignmentDto
{
    [JsonPropertyName("resource_id")]
    public Guid ResourceId { get; set; }
    
    [JsonPropertyName("hours_assigned")]
    public int HoursAssigned { get; set; }
    
    [JsonPropertyName("start_date")]
    public string StartDate { get; set; } = string.Empty;
    
    [JsonPropertyName("end_date")]
    public string EndDate { get; set; } = string.Empty;
}

public class UpdateTaskDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("project_id")]
    public Guid ProjectId { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("start_date")]
    public string StartDate { get; set; } = string.Empty;
    
    [JsonPropertyName("end_date")]
    public string EndDate { get; set; } = string.Empty;
    
    [JsonPropertyName("assignee_id")]
    public Guid AssigneeId { get; set; }
    
    [JsonPropertyName("priority")]
    public string Priority { get; set; } = string.Empty;
    
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
    
    [JsonPropertyName("completed")]
    public bool Completed { get; set; }
    
    [JsonPropertyName("progress")]
    public int Progress { get; set; }
    
    [JsonPropertyName("budget_allocated")]
    public decimal BudgetAllocated { get; set; }
    
    [JsonPropertyName("estimated_hours")]
    public int EstimatedHours { get; set; }
    
    [JsonPropertyName("assignments")]
    public List<CreateResourceAssignmentDto> Assignments { get; set; } = new();
}

public class CreateTaskResponseDto
{
    [JsonPropertyName("task")]
    public TaskDto Task { get; set; } = null!;
    
    [JsonPropertyName("new_assignments")]
    public List<ResourceAssignmentDto> NewAssignments { get; set; } = new();
    
    [JsonPropertyName("updated_resources")]
    public List<ResourceDto> UpdatedResources { get; set; } = new();
}

public class UpdateTaskResponseDto
{
    [JsonPropertyName("task")]
    public TaskDto Task { get; set; } = null!;
    
    [JsonPropertyName("updated_assignments")]
    public List<ResourceAssignmentDto> UpdatedAssignments { get; set; } = new();
}

