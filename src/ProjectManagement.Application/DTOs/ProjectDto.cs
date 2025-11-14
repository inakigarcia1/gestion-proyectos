using System.Text.Json.Serialization;

namespace ProjectManagement.Application.DTOs;

public class ProjectDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("start_date")]
    public string StartDate { get; set; } = string.Empty;
    
    [JsonPropertyName("end_date")]
    public string EndDate { get; set; } = string.Empty;
    
    [JsonPropertyName("total_budget")]
    public decimal TotalBudget { get; set; }
    
    [JsonPropertyName("manager_id")]
    public Guid ManagerId { get; set; }
    [JsonPropertyName("client_id")]
    public Guid ClientId { get; set; }
    
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}

public class CreateProjectDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("start_date")]
    public string StartDate { get; set; } = string.Empty;
    
    [JsonPropertyName("end_date")]
    public string EndDate { get; set; } = string.Empty;
    
    [JsonPropertyName("total_budget")]
    public decimal TotalBudget { get; set; }
    
    [JsonPropertyName("manager_id")]
    public Guid ManagerId { get; set; }
    [JsonPropertyName("client_id")]
    public Guid ClientId { get; set; }
}

