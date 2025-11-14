namespace ProjectManagement.Domain.Entities;

public class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalBudget { get; set; }
    public Guid? ManagerId { get; set; }
    public ProjectStatus Status { get; set; }
    
    public TeamMember Manager { get; set; } = null!;
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    public Client? Client { get; set; }
    public Guid? ClientId { get; set; }
}

