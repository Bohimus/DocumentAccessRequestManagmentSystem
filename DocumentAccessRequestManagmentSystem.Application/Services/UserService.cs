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
}
