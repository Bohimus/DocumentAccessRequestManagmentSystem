using DocumentAccessRequestManagmentSystem.Domain.Models;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;

public interface IUserRepository
{
    Task<IEnumerable<UserEntity>> GetUsers();
}
