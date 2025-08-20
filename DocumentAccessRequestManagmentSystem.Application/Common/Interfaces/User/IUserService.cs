using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.User;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;

public interface IUserService
{
    Task<IEnumerable<ReadUserDTO>> GetUsers();
    Task<ReadUserDTO?> GetUser(GetUserDTO item);
    Task<ReadUserDTO?> CreateUser(CreateUserDTO item);
}
