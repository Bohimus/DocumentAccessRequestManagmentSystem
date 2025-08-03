using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.Users;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;

public interface IUserService
{
    Task<IEnumerable<UserDTO>> GetUsers();
}
