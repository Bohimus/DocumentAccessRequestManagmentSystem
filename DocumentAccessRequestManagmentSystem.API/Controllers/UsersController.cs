using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.RequestDecision;
using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.User;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;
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

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUser(Guid id)
    {
        var request = new GetUserDTO(id);

        var accessRequest = await _userService.GetUser(request);

        if (accessRequest == null)
        {
            return NotFound();
        }

        return Ok(accessRequest);
    }

    [HttpPost]
    public async Task<IActionResult> PostRequestDecision([FromBody] CreateUserDTO request)
    {
        var user = await _userService.CreateUser(request);

        if (user == null)
        {
            return BadRequest();
        }

        return CreatedAtAction(nameof(GetUser), new { user.Id, user.Username }, user);
    }
}
