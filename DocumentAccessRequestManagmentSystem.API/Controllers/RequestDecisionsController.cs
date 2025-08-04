using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.AccessRequest;
using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.RequestDecision;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.AccessRequest;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;
using Microsoft.AspNetCore.Mvc;

namespace DocumentAccessRequestManagmentSystem.API.Controllers;

[ApiController]
[Route("[controller]")]
public class RequestDecisionsController : ControllerBase
{
    private readonly IRequestDecisionService _requestDecisionService;

    public RequestDecisionsController(IRequestDecisionService requestDecisionService)
    {
        _requestDecisionService = requestDecisionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetRequestDecisions()
    {
        var requestDecisions = await _requestDecisionService.GetRequestDecisions();
        return Ok(requestDecisions);
    }

    [HttpGet("{userId:guid}/{documentId:guid}")]
    public async Task<IActionResult> GetRequestDecision(Guid userId, Guid documentId)
    {
        var request = new GetRequestDecisionDTO(userId, documentId);

        var accessRequest = await _requestDecisionService.GetRequestDecision(request);
        
        if (accessRequest == null)
        {
            return NotFound();
        }

        return Ok(accessRequest);
    }

    [HttpPost]
    public async Task<IActionResult> PostRequestDecision([FromBody] CreateRequestDecisionDTO request)
    {
        var requestDecision = await _requestDecisionService.CreateRequestDecision(request);

        if (requestDecision == null)
        {
            return BadRequest();
        }

        return CreatedAtAction(nameof(GetRequestDecision), new { requestDecision.UserId, requestDecision.DocumentId }, requestDecision);
    }
}
