using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.AccessRequest;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.AccessRequest;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata;

namespace DocumentAccessRequestManagmentSystem.API.Controllers;

[ApiController]
[Route("[controller]")]
public class AccessRequestsController : ControllerBase
{
    private readonly IAccessRequestService _accessRequestService;

    public AccessRequestsController(IAccessRequestService accessRequestService)
    {
        _accessRequestService = accessRequestService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAccessRequests()
    {
        var accessRequests = await _accessRequestService.GetAccessRequests();
        return Ok(accessRequests);
    }

    [HttpGet("{userId:guid}/{documentId:guid}")]
    public async Task<IActionResult> GetAccessRequest(Guid userId, Guid documentId)
    {
        var request = new GetAccessRequestDTO(userId, documentId);

        var accessRequest = await _accessRequestService.GetAccessRequest(request);
        
        if (accessRequest == null)
        {
            return NotFound();
        }

        return Ok(accessRequest);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccessRequest([FromBody] CreateAccessRequestDTO request)
    {
        var accessRequest = await _accessRequestService.CreateAccessRequest(request);

        if (accessRequest == null)
        {
            return BadRequest();
        }

        return CreatedAtAction(nameof(GetAccessRequest), new { accessRequest.UserId, accessRequest.DocumentId }, accessRequest);
    }
}
