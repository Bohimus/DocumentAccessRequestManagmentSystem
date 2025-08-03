using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;
using Microsoft.AspNetCore.Mvc;

namespace DocumentAccessRequestManagmentSystem.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userService.GetUsers();
        return Ok(users);
    }
}
