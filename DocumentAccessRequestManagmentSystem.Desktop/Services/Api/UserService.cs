using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.User;
using DocumentAccessRequestManagmentSystem.Desktop.Models;

namespace DocumentAccessRequestManagmentSystem.Desktop.Services.Api;

public class UserService
{
    private readonly ApiClient _apiClient;

    public UserService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<ReadUserModel>> GetUsersAsync()
    {
        var dtos = await _apiClient.GetAsync<List<ReadUserDTO>>("Users");

        return dtos is null ? [] : [.. dtos.Select(dto => new ReadUserModel
        (
            Id: dto.Id,
            Username: dto.Username
        ))];
    }

    public async Task<bool> CreateUserAsync(CreateUserModel user)
    {
        var dto = new CreateUserDTO(user.Username);

        return await _apiClient.PostAsync<CreateUserDTO>("Users", dto);
    }
}
