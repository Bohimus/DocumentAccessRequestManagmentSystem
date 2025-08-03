using DocumentAccessRequestManagmentSystem.Domain.Models;

namespace DocumentAccessRequestManagmentSystem.Infrastructure.Data.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetUsers();
}
