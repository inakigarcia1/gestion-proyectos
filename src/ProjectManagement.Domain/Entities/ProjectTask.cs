namespace ProjectManagement.Domain.Entities;

public class ProjectTask
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid AssigneeId { get; set; }
    public Priority Priority { get; set; }
    public ProjectTaskStatus Status { get; set; }
    public bool Completed { get; set; }
    public int Progress { get; set; }
    public decimal BudgetAllocated { get; set; }
    public int EstimatedHours { get; set; }
    
    public Project Project { get; set; } = null!;
    public TeamMember Assignee { get; set; } = null!;
    public ICollection<ResourceAssignment> ResourceAssignments { get; set; } = new List<ResourceAssignment>();
}

