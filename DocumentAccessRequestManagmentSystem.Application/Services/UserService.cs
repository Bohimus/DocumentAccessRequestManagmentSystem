using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.User;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;

namespace DocumentAccessRequestManagmentSystem.Application.Services;

internal class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<ReadUserDTO>> GetUsers()
    {
        var users = await _userRepository.GetUsers();
        return users.Select(u => new ReadUserDTO(u.Id, u.Username));
    }

    public async Task<ReadUserDTO?> GetUser(GetUserDTO item)
    {
        var user = await _userRepository.GetUser(item.Id);
        return user is null ? null : new ReadUserDTO(user.Id, user.Username);
    }

    public async Task<ReadUserDTO?> CreateUser(CreateUserDTO item)
    {
        var user = await _userRepository.CreateUser(item.Username);
        return user is null ? null : new ReadUserDTO(user.Id, user.Username);
    }
}
