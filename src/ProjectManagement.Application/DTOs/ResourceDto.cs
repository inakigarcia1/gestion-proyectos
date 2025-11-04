using System.Text.Json.Serialization;

namespace ProjectManagement.Application.DTOs;

public class ResourceDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    
    [JsonPropertyName("hourly_rate")]
    public decimal HourlyRate { get; set; }
    
    [JsonPropertyName("assigned_hours")]
    public int AssignedHours { get; set; }
    
    [JsonPropertyName("available_hours")]
    public int AvailableHours { get; set; }
    
    [JsonPropertyName("total_hours")]
    public int TotalHours { get; set; }
}

public class CreateResourceDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    
    [JsonPropertyName("hourly_rate")]
    public decimal HourlyRate { get; set; }
    
    [JsonPropertyName("assigned_hours")]
    public int AssignedHours { get; set; }
    
    [JsonPropertyName("available_hours")]
    public int AvailableHours { get; set; }
    
    [JsonPropertyName("total_hours")]
    public int TotalHours { get; set; }
}

