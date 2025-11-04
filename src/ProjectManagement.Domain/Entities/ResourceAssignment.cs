namespace ProjectManagement.Domain.Entities;

public class ResourceAssignment
{
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public Guid ResourceId { get; set; }
    public int HoursAssigned { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public ProjectTask Task { get; set; } = null!;
    public Resource Resource { get; set; } = null!;
}

