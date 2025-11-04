namespace ProjectManagement.Domain.Entities;

public class TeamMember
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Dni { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Domicilio { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

