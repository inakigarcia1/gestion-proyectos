using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Services;

public interface IClientService
{
    Task<List<Client>> GetClients();
}