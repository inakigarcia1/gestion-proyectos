namespace ProjectManagement.Domain.Entities;

public class Resource
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ResourceType Type { get; set; }
    public decimal HourlyRate { get; set; }
    public int AssignedHours { get; set; }
    public int AvailableHours { get; set; }
    public int TotalHours { get; set; }
    
    public ICollection<ResourceAssignment> ResourceAssignments { get; set; } = new List<ResourceAssignment>();
}

