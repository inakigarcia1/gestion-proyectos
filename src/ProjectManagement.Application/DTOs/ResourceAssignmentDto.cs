using System.Text.Json.Serialization;

namespace ProjectManagement.Application.DTOs;

public class ResourceAssignmentDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("task_id")]
    public Guid TaskId { get; set; }
    
    [JsonPropertyName("resource_id")]
    public Guid ResourceId { get; set; }
    
    [JsonPropertyName("hours_assigned")]
    public int HoursAssigned { get; set; }
    
    [JsonPropertyName("start_date")]
    public string StartDate { get; set; } = string.Empty;
    
    [JsonPropertyName("end_date")]
    public string EndDate { get; set; } = string.Empty;
}

