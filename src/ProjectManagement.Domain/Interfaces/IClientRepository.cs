using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Domain.Interfaces;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();
}