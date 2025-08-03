using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.Users;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;
using DocumentAccessRequestManagmentSystem.Infrastructure.Data.Repositories;

namespace DocumentAccessRequestManagmentSystem.Application.Services;

internal class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserDTO>> GetUsers()
    {
        var users = await _userRepository.GetUsers();
        return users.Select(u => new UserDTO(Username: u.Username));
    }
}
